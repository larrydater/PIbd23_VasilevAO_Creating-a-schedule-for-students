using Creating_a_schedule_for_students.Entities;
using Creating_a_schedule_for_students.Repositories;
using Creating_a_schedule_for_students.Reporting.Builders;

namespace Creating_a_schedule_for_students.Reporting.Services;

public sealed class WordReportService
{
    private readonly IClassroomRepository _classrooms;
    private readonly IStudentGroupRepository _groups;
    private readonly ITeacherRepository _teachers;
    private readonly IDisciplineRepository _disciplines;

    public WordReportService(IClassroomRepository classrooms, IStudentGroupRepository groups, ITeacherRepository teachers, IDisciplineRepository disciplines)
    { _classrooms = classrooms; _groups = groups; _teachers = teachers; _disciplines = disciplines; }

    public void Create(string path, bool classrooms, bool groups, bool teachers, bool disciplines)
    {
        var builder = new WordBuilder(path).AddHeading("Справочники расписания студентов").AddText($"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}");
        if (classrooms) builder.AddHeading("Аудитории").AddTable(new[] { "ID", "Номер", "Вместимость", "Тип" }, _classrooms.ReadClassrooms().Select(x => new[] { x.Id.ToString(), x.Number, x.Capacity.ToString(), x.ClassroomType.ToString() }), new[] { 2.0, 4.0, 3.0, 5.0 });
        if (groups) builder.AddHeading("Учебные группы").AddTable(new[] { "ID", "Название", "Курс", "Количество студентов" }, _groups.ReadStudentGroups().Select(x => new[] { x.Id.ToString(), x.Name, x.Course.ToString(), x.StudentsCount.ToString() }), new[] { 2.0, 5.0, 2.0, 4.0 });
        if (teachers) builder.AddHeading("Преподаватели").AddTable(new[] { "ID", "ФИО", "Должность" }, _teachers.ReadTeachers().Select(x => new[] { x.Id.ToString(), x.Name, x.TeacherPost.ToString() }), new[] { 2.0, 6.0, 5.0 });
        if (disciplines) builder.AddHeading("Дисциплины").AddTable(new[] { "ID", "Название" }, _disciplines.ReadDisciplines().Select(x => new[] { x.Id.ToString(), x.Name }), new[] { 2.0, 10.0 });
        builder.Save();
    }
}
