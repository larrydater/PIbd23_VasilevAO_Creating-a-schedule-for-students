using Creating_a_schedule_for_students.Entities;
using Creating_a_schedule_for_students.Repositories;
using Creating_a_schedule_for_students.Reporting.Services;
using Microsoft.Extensions.Logging;

namespace Creating_a_schedule_for_students.Forms;

public sealed class ReportExcelForm : Form
{
    private readonly ExcelReportService _service;
    private readonly ILogger<ReportExcelForm> _logger;
    private readonly ComboBox _group = new() { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill };
    private readonly DateTimePicker _from = new() { Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddMonths(-1), Dock = DockStyle.Fill };
    private readonly DateTimePicker _to = new() { Format = DateTimePickerFormat.Short, Value = DateTime.Today, Dock = DockStyle.Fill };

    public ReportExcelForm(ExcelReportService service, IStudentGroupRepository groups, ILogger<ReportExcelForm> logger)
    {
        _service = service;
        _logger = logger;

        Text = "Отчет Excel — учебные планы группы";
        Width = 520;
        Height = 270;
        MinimumSize = new Size(480, 250);
        StartPosition = FormStartPosition.CenterParent;

        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(15),
            ColumnCount = 2,
            RowCount = 4
        };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 115));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        panel.Controls.Add(new Label { Text = "Учебная группа:", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 0);
        panel.Controls.Add(_group, 1, 0);
        panel.Controls.Add(new Label { Text = "Дата с:", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 1);
        panel.Controls.Add(_from, 1, 1);
        panel.Controls.Add(new Label { Text = "Дата по:", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 2);
        panel.Controls.Add(_to, 1, 2);

        var button = new Button { Text = "Сформировать Excel", AutoSize = true, Anchor = AnchorStyles.Right };
        button.Click += Generate;
        panel.Controls.Add(button, 1, 3);
        Controls.Add(panel);

        var groupList = groups.ReadStudentGroups().OrderBy(x => x.Name).ToList();
        _group.DataSource = groupList;
        _group.DisplayMember = nameof(StudentGroup.Name);
        _group.ValueMember = nameof(StudentGroup.Id);
        if (groupList.Count == 0)
        {
            _group.Enabled = false;
            button.Enabled = false;
            MessageBox.Show("Сначала добавьте хотя бы одну учебную группу.", "Нет учебных групп",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    private void Generate(object? sender, EventArgs e)
    {
        if (_group.SelectedValue is not int groupId)
        {
            MessageBox.Show("Выберите учебную группу.");
            return;
        }

        if (_from.Value.Date > _to.Value.Date)
        {
            MessageBox.Show("Начальная дата позже конечной.");
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Filter = "Книга Excel (*.xlsx)|*.xlsx",
            DefaultExt = "xlsx",
            FileName = "УчебныеПланыГруппы.xlsx"
        };
        if (dialog.ShowDialog() != DialogResult.OK) return;

        try
        {
            var groupName = (_group.SelectedItem as StudentGroup)?.Name ?? groupId.ToString();
            _logger.LogInformation("Формирование Excel-отчета для группы {GroupId} за период {From} - {To}",
                groupId, _from.Value.Date, _to.Value.Date);
            _service.Create(dialog.FileName, _from.Value, _to.Value, groupId, groupName);
            _logger.LogInformation("Excel-отчет успешно сформирован: {Path}", dialog.FileName);
            MessageBox.Show("Excel-отчет успешно сформирован.", "Готово",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка формирования Excel-отчета");
            MessageBox.Show("Не удалось сформировать Excel-отчет. Подробности записаны в лог.",
                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
