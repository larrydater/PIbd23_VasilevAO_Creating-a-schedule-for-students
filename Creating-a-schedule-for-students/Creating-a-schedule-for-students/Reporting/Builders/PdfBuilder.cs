
using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Shapes.Charts;
using MigraDoc.Rendering;
using PdfSharp.Fonts;

namespace Creating_a_schedule_for_students.Reporting.Builders;

public sealed class PdfBuilder
{
    private readonly Document _document = new();
    private readonly Section _section;

    static PdfBuilder()
    {
        GlobalFontSettings.UseWindowsFontsUnderWindows = true;
    }

    public PdfBuilder()
    {
        _document.Info.Title = "Отчет по расписанию";

        _document.Styles[StyleNames.Normal]!.Font.Name = "Times New Roman";
        _document.Styles[StyleNames.Normal]!.Font.Size = 10;

        _section = _document.AddSection();
        _section.PageSetup.TopMargin = Unit.FromCentimeter(2);
    }

    public PdfBuilder AddHeading(string text)
    {
        var paragraph = _section.AddParagraph(text, StyleNames.Heading1);
        paragraph.Format.Font.Name = "Times New Roman";
        paragraph.Format.Font.Bold = true;
        paragraph.Format.SpaceAfter = Unit.FromCentimeter(0.5);

        return this;
    }

    public PdfBuilder AddText(string text)
    {
        var paragraph = _section.AddParagraph(text);
        paragraph.Format.Font.Name = "Times New Roman";
        paragraph.Format.SpaceAfter = Unit.FromCentimeter(0.3);

        return this;
    }

    public PdfBuilder AddPieChart(IEnumerable<(string Label, int Value)> values)
    {
        var items = values.Where(x => x.Value > 0).ToList();

        if (items.Count == 0)
        {
            AddText("За выбранную дату нет данных для построения диаграммы.");
            return this;
        }

        var chart = _section.AddChart(ChartType.Pie2D);
        chart.Width = Unit.FromCentimeter(15);
        chart.Height = Unit.FromCentimeter(10);

        var series = chart.SeriesCollection.AddSeries();
        series.Add(items.Select(x => (double)x.Value).ToArray());

        series.HasDataLabel = true;

        var xSeries = chart.XValues.AddXSeries();
        xSeries.Add(items.Select(x => x.Label).ToArray());

        chart.DataLabel.Type = DataLabelType.Percent;
        chart.DataLabel.Position = DataLabelPosition.OutsideEnd;

        chart.RightArea.AddLegend();

        return this;
    }

    public void Save(string path)
    {
        var renderer = new PdfDocumentRenderer
        {
            Document = _document
        };

        renderer.RenderDocument();
        renderer.PdfDocument.Save(path);
    }
}
