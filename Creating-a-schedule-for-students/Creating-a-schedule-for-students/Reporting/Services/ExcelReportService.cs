using Creating_a_schedule_for_students.Repositories;
using Creating_a_schedule_for_students.Reporting.Builders;

namespace Creating_a_schedule_for_students.Reporting.Services;

public sealed class ExcelReportService
{
    private readonly ICurriculumPlanRepository _plans;

    public ExcelReportService(ICurriculumPlanRepository plans)
    {
        _plans = plans;
    }

    public void Create(string path, DateTime from, DateTime to, int studentGroupId, string groupName)
    {
        if (from.Date > to.Date)
            throw new ArgumentException("Начальная дата не может быть позже конечной.");
        if (studentGroupId <= 0)
            throw new ArgumentException("Не выбрана учебная группа.");

        var startUtc = DateTime.SpecifyKind(from.Date, DateTimeKind.Local).ToUniversalTime();
        var endUtc = DateTime.SpecifyKind(to.Date.AddDays(1), DateTimeKind.Local).ToUniversalTime();

        var plans = _plans.ReadCurriculumPlans(studentGroupId)
            .Where(x => x.CreatedAt >= startUtc && x.CreatedAt < endUtc)
            .OrderBy(x => x.Semester)
            .ThenBy(x => x.Id)
            .ToList();

        var rows = new List<string[]>();
        var totalLectures = 0;
        var totalLabs = 0;
        var totalLessons = 0;

        foreach (var plan in plans)
        {
            var disciplines = plan.CurriculumPlanDisciplines
                .OrderBy(x => x.Discipline?.Name)
                .ToList();

            if (disciplines.Count == 0)
            {
                rows.Add(new[] { $"План №{plan.Id}", plan.Semester.ToString(), "Дисциплины не указаны", "0", "0", "0" });
                rows.Add(new[] { "", "", $"Итого по плану №{plan.Id}", "0", "0", "0" });
                continue;
            }

            var planLectures = 0;
            var planLabs = 0;

            foreach (var item in disciplines)
            {
                var lectures = item.LecturesCount;
                var labs = item.LabsCount;
                var lessons = lectures + labs;

                planLectures += lectures;
                planLabs += labs;

                rows.Add(new[]
                {
                    $"План №{plan.Id}",
                    plan.Semester.ToString(),
                    item.Discipline?.Name ?? $"Дисциплина №{item.DisciplineId}",
                    lectures.ToString(),
                    labs.ToString(),
                    lessons.ToString()
                });
            }

            var planTotal = planLectures + planLabs;
            rows.Add(new[]
            {
                "",
                "",
                $"Итого по плану №{plan.Id}",
                planLectures.ToString(),
                planLabs.ToString(),
                planTotal.ToString()
            });

            totalLectures += planLectures;
            totalLabs += planLabs;
            totalLessons += planTotal;
        }

        var totals = new[]
        {
            "Итого по группе", "", "",
            totalLectures.ToString(),
            totalLabs.ToString(),
            totalLessons.ToString()
        };

        new ExcelBuilder(path)
            .AddHeading($"Учебные планы группы: {groupName}")
            .AddText($"Период создания планов: {from:dd.MM.yyyy} - {to:dd.MM.yyyy}.")
            .AddTable(
                new[] { "Учебный план", "Семестр", "Дисциплина", "Лекции", "Лабораторные", "Всего занятий" },
                rows,
                totals)
            .Save();
    }
}
