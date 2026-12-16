using Creating_a_schedule_for_students.Reporting.Services;
using Microsoft.Extensions.Logging;

namespace Creating_a_schedule_for_students.Forms;

public sealed class ReportWordForm : Form
{
    private readonly WordReportService _service;
    private readonly ILogger<ReportWordForm> _logger;
    private readonly CheckBox _classrooms = new() { Text = "Аудитории", Checked = true, AutoSize = true };
    private readonly CheckBox _groups = new() { Text = "Учебные группы", Checked = true, AutoSize = true };
    private readonly CheckBox _teachers = new() { Text = "Преподаватели", Checked = true, AutoSize = true };
    private readonly CheckBox _disciplines = new() { Text = "Дисциплины", Checked = true, AutoSize = true };

    public ReportWordForm(WordReportService service, ILogger<ReportWordForm> logger)
    {
        _service = service; _logger = logger;
        Text = "Отчет Word — справочники"; Width = 420; Height = 300; StartPosition = FormStartPosition.CenterParent;
        var panel = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, Padding = new Padding(18) };
        panel.Controls.Add(new Label { Text = "Выберите справочники для выгрузки:", AutoSize = true, Font = new Font(Font, FontStyle.Bold) });
        panel.Controls.AddRange(new Control[] { _classrooms, _groups, _teachers, _disciplines });
        var button = new Button { Text = "Сформировать Word", AutoSize = true };
        button.Click += Generate;
        panel.Controls.Add(button); Controls.Add(panel);
    }

    private void Generate(object? sender, EventArgs e)
    {
        if (!_classrooms.Checked && !_groups.Checked && !_teachers.Checked && !_disciplines.Checked)
        { MessageBox.Show("Выберите хотя бы один справочник."); return; }
        using var dialog = new SaveFileDialog { Filter = "Документ Word (*.docx)|*.docx", DefaultExt = "docx", FileName = "Справочники.docx" };
        if (dialog.ShowDialog() != DialogResult.OK) return;
        try
        {
            _logger.LogInformation("Формирование Word-отчета. Аудитории={Classrooms}, группы={Groups}, преподаватели={Teachers}, дисциплины={Disciplines}", _classrooms.Checked, _groups.Checked, _teachers.Checked, _disciplines.Checked);
            _service.Create(dialog.FileName, _classrooms.Checked, _groups.Checked, _teachers.Checked, _disciplines.Checked);
            _logger.LogInformation("Word-отчет успешно сформирован: {Path}", dialog.FileName);
            MessageBox.Show("Word-отчет успешно сформирован.", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex) { _logger.LogError(ex, "Ошибка формирования Word-отчета"); MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }
}
