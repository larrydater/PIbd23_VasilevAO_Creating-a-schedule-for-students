using Creating_a_schedule_for_students.Repositories;
using Creating_a_schedule_for_students.Reporting.Builders;

namespace Creating_a_schedule_for_students.Reporting.Services;

public sealed class ExcelReportService
{
    private readonly IStudentGroupRepository _groups;
    private readonly ILessonRepository _lessons;
    private readonly ICurriculumPlanRepository _plans;

    public ExcelReportService(IStudentGroupRepository groups, ILessonRepository lessons, ICurriculumPlanRepository plans)
    { _groups = groups; _lessons = lessons; _plans = plans; }

    public void Create(string path, DateTime from, DateTime to)
    {
        if (from.Date > to.Date) throw new ArgumentException("Начальная дата не может быть позже конечной.");
        var startUtc = DateTime.SpecifyKind(from.Date, DateTimeKind.Local).ToUniversalTime();
        var endUtc = DateTime.SpecifyKind(to.Date.AddDays(1), DateTimeKind.Local).ToUniversalTime();
        var lessons = _lessons.ReadLessons().Where(x => x.CreatedAt >= startUtc && x.CreatedAt < endUtc).ToList();
        var plans = _plans.ReadCurriculumPlans().Where(x => x.CreatedAt >= startUtc && x.CreatedAt < endUtc).ToList();
        var groups = _groups.ReadStudentGroups().ToList();

        var lessonCounts = lessons.GroupBy(x => x.StudentGroupId).ToDictionary(x => x.Key, x => x.Count());
        var planCounts = plans.GroupBy(x => x.StudentGroupId).ToDictionary(x => x.Key, x => x.Count());
        var rows = groups.Select(group => new
        {
            group.Id,
            group.Name,
            Lessons = lessonCounts.GetValueOrDefault(group.Id),
            Plans = planCounts.GetValueOrDefault(group.Id)
        }).ToList();
        var totalLessons = rows.Sum(x => x.Lessons);
        var totalPlans = rows.Sum(x => x.Plans);
        var total = new[] { "Итого", "", totalLessons.ToString(), totalPlans.ToString(), (totalLessons + totalPlans).ToString() };
        var data = rows.Select(x => new[] { x.Id.ToString(), x.Name, x.Lessons.ToString(), x.Plans.ToString(), (x.Lessons + x.Plans).ToString() });
        new ExcelBuilder(path)
            .AddHeading("Отчет по операциям в разрезе учебных групп")
            .AddText($"Период: {from:dd.MM.yyyy} — {to:dd.MM.yyyy}. Учитывается дата создания записи.")
            .AddTable(new[] { "ID группы", "Учебная группа", "Занятий", "Учебных планов", "Всего операций" }, data, total)
            .Save();
    }
}
