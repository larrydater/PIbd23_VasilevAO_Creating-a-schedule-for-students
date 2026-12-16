using Creating_a_schedule_for_students.Repositories;
using Creating_a_schedule_for_students.Reporting.Builders;

namespace Creating_a_schedule_for_students.Reporting.Services;

public sealed class PdfReportService
{
    private readonly ILessonRepository _lessons;
    public PdfReportService(ILessonRepository lessons) => _lessons = lessons;

    public void Create(string path, DateTime date)
    {
        var dayStart = DateTime.SpecifyKind(date.Date, DateTimeKind.Local).ToUniversalTime();
        var dayEnd = DateTime.SpecifyKind(date.Date.AddDays(1), DateTimeKind.Local).ToUniversalTime();
        var data = _lessons.ReadLessons()
            .Where(x => x.CreatedAt >= dayStart && x.CreatedAt < dayEnd)
            .GroupBy(x => x.LessonType)
            .Select(x => (Label: x.Key.ToString(), Value: x.Count()))
            .ToList();
        new PdfBuilder()
            .AddHeading("Отчет по занятиям")
            .AddText($"Дата создания занятий: {date:dd.MM.yyyy}")
            .AddText("Распределение занятий по типам")
            .AddPieChart(data)
            .Save(path);
    }
}
