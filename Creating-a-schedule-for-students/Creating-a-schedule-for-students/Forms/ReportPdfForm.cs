using Creating_a_schedule_for_students.Reporting.Services;
using Microsoft.Extensions.Logging;

namespace Creating_a_schedule_for_students.Forms;

public sealed class ReportPdfForm : Form
{
    private readonly PdfReportService _service;
    private readonly ILogger<ReportPdfForm> _logger;
    private readonly DateTimePicker _date = new() { Format = DateTimePickerFormat.Short, Value = DateTime.Today };

    public ReportPdfForm(PdfReportService service, ILogger<ReportPdfForm> logger)
    {
        _service = service; _logger = logger;
        Text = "Отчет PDF — диаграмма занятий"; Width = 390; Height = 180; StartPosition = FormStartPosition.CenterParent;
        var panel = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(18), FlowDirection = FlowDirection.TopDown };
        panel.Controls.Add(new Label { Text = "Дата создания занятий:", AutoSize = true }); panel.Controls.Add(_date);
        var button = new Button { Text = "Сформировать PDF", AutoSize = true }; button.Click += Generate; panel.Controls.Add(button); Controls.Add(panel);
    }

    private void Generate(object? sender, EventArgs e)
    {
        using var dialog = new SaveFileDialog { Filter = "Документ PDF (*.pdf)|*.pdf", DefaultExt = "pdf", FileName = "ДиаграммаЗанятий.pdf" };
        if (dialog.ShowDialog() != DialogResult.OK) return;
        try
        {
            _logger.LogInformation("Формирование PDF-отчета по занятиям за дату {Date}", _date.Value.Date);
            _service.Create(dialog.FileName, _date.Value);
            _logger.LogInformation("PDF-отчет успешно сформирован: {Path}", dialog.FileName);
            MessageBox.Show("PDF-отчет успешно сформирован.", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex) { _logger.LogError(ex, "Ошибка формирования PDF-отчета"); MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }
}
