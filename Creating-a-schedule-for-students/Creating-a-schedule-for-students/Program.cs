
using Creating_a_schedule_for_students.Data;
using Creating_a_schedule_for_students.Forms;
using Creating_a_schedule_for_students.Repositories;
using Creating_a_schedule_for_students.Repositories.Implementations;
using Creating_a_schedule_for_students.Reporting.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PdfSharp.Fonts;
using Serilog;
using Unity;
using Unity.Lifetime;

namespace Creating_a_schedule_for_students
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            GlobalFontSettings.UseWindowsFontsUnderWindows = true;
            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

            Log.Logger = new LoggerConfiguration()
                .ReadFrom.Configuration(configuration)
                .CreateLogger();

            try
            {
                using var loggerFactory = LoggerFactory.Create(builder =>
                    builder.AddSerilog(Log.Logger));

                using var container = CreateContainer(loggerFactory);

                ApplicationConfiguration.Initialize();
                Application.Run(container.Resolve<FormSchedule>());
            }
            catch (Exception ex)
            {
                Log.Fatal(ex, "Ошибка при запуске приложения");
                MessageBox.Show(
                    "Не удалось запустить приложение. Смотри в логах.",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                Log.CloseAndFlush();
            }
        }

        private static IUnityContainer CreateContainer(ILoggerFactory loggerFactory)
        {
            var container = new UnityContainer();
            container.RegisterInstance<IUnityContainer>(container);
            container.RegisterType<DataContext>(new TransientLifetimeManager());
            container.RegisterInstance<ILogger<ClassroomRepository>>(loggerFactory.CreateLogger<ClassroomRepository>());
            container.RegisterInstance<ILogger<StudentGroupRepository>>(loggerFactory.CreateLogger<StudentGroupRepository>());
            container.RegisterInstance<ILogger<TeacherRepository>>(loggerFactory.CreateLogger<TeacherRepository>());
            container.RegisterInstance<ILogger<DisciplineRepository>>(loggerFactory.CreateLogger<DisciplineRepository>());
            container.RegisterInstance<ILogger<LessonRepository>>(loggerFactory.CreateLogger<LessonRepository>());
            container.RegisterInstance<ILogger<CurriculumPlanRepository>>(loggerFactory.CreateLogger<CurriculumPlanRepository>());
            container.RegisterType<IClassroomRepository, ClassroomRepository>(new TransientLifetimeManager());
            container.RegisterType<IStudentGroupRepository, StudentGroupRepository>(new TransientLifetimeManager());
            container.RegisterType<ITeacherRepository, TeacherRepository>(new TransientLifetimeManager());
            container.RegisterType<IDisciplineRepository, DisciplineRepository>(new TransientLifetimeManager());
            container.RegisterType<ILessonRepository, LessonRepository>(new TransientLifetimeManager());
            container.RegisterType<ICurriculumPlanRepository, CurriculumPlanRepository>(new TransientLifetimeManager());
            container.RegisterInstance<ILogger<ReportWordForm>>(loggerFactory.CreateLogger<ReportWordForm>());
            container.RegisterInstance<ILogger<ReportExcelForm>>(loggerFactory.CreateLogger<ReportExcelForm>());
            container.RegisterInstance<ILogger<ReportPdfForm>>(loggerFactory.CreateLogger<ReportPdfForm>());
            container.RegisterType<WordReportService>(new TransientLifetimeManager());
            container.RegisterType<ExcelReportService>(new TransientLifetimeManager());
            container.RegisterType<PdfReportService>(new TransientLifetimeManager());
            return container;
        }
    }
}
