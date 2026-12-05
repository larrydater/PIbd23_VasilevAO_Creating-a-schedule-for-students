using Creating_a_schedule_for_students.Reporting.Services;
using Microsoft.Extensions.Logging;

namespace Creating_a_schedule_for_students.Forms;

public sealed class ReportExcelForm : Form
{
    private readonly ExcelReportService _service;
    private readonly ILogger<ReportExcelForm> _logger;
    private readonly DateTimePicker _from = new() { Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddMonths(-1) };
    private readonly DateTimePicker _to = new() { Format = DateTimePickerFormat.Short, Value = DateTime.Today };

    public ReportExcelForm(ExcelReportService service, ILogger<ReportExcelForm> logger)
    {
        _service = service; _logger = logger;
        Text = "Отчет Excel — операции по группам"; Width = 430; Height = 240; StartPosition = FormStartPosition.CenterParent;
        var panel = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(15), ColumnCount = 2, RowCount = 4 };
        panel.Controls.Add(new Label { Text = "Справочник:", AutoSize = true }, 0, 0);
        panel.Controls.Add(new Label { Text = "Учебные группы (операции: занятия и учебные планы)", AutoSize = true }, 1, 0);
        panel.Controls.Add(new Label { Text = "Дата с:", AutoSize = true }, 0, 1); panel.Controls.Add(_from, 1, 1);
        panel.Controls.Add(new Label { Text = "Дата по:", AutoSize = true }, 0, 2); panel.Controls.Add(_to, 1, 2);
        var button = new Button { Text = "Сформировать Excel", AutoSize = true }; button.Click += Generate; panel.Controls.Add(button, 1, 3);
        Controls.Add(panel);
    }

    private void Generate(object? sender, EventArgs e)
    {
        if (_from.Value.Date > _to.Value.Date) { MessageBox.Show("Начальная дата позже конечной."); return; }
        using var dialog = new SaveFileDialog { Filter = "Книга Excel (*.xlsx)|*.xlsx", DefaultExt = "xlsx", FileName = "ОперацииПоГруппам.xlsx" };
        if (dialog.ShowDialog() != DialogResult.OK) return;
        try
        {
            _logger.LogInformation("Формирование Excel-отчета по группам за период {From} — {To}", _from.Value.Date, _to.Value.Date);
            _service.Create(dialog.FileName, _from.Value, _to.Value);
            _logger.LogInformation("Excel-отчет успешно сформирован: {Path}", dialog.FileName);
            MessageBox.Show("Excel-отчет успешно сформирован.", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex) { _logger.LogError(ex, "Ошибка формирования Excel-отчета"); MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }
}
