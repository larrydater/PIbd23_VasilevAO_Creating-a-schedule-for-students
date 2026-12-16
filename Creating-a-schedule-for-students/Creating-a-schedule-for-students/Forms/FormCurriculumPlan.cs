using Serilog;
using Creating_a_schedule_for_students.Entities;
using Creating_a_schedule_for_students.Repositories;

namespace Creating_a_schedule_for_students.Forms;

public partial class FormCurriculumPlan : Form
{
    private readonly ICurriculumPlanRepository _curriculumPlanRepository;

    public FormCurriculumPlan(ICurriculumPlanRepository curriculumPlanRepository,
        IStudentGroupRepository studentGroupRepository, IDisciplineRepository disciplineRepository)
    {
        InitializeComponent();
        _curriculumPlanRepository = curriculumPlanRepository ??
            throw new ArgumentNullException(nameof(curriculumPlanRepository));

        comboBoxStudentGroup.DataSource = studentGroupRepository.ReadStudentGroups();
        comboBoxStudentGroup.DisplayMember = "Name";
        comboBoxStudentGroup.ValueMember = "Id";

        ColumnDiscipline.DataSource = disciplineRepository.ReadDisciplines();
        ColumnDiscipline.DisplayMember = "Name";
        ColumnDiscipline.ValueMember = "Id";
    }

    private void ButtonSave_Click(object sender, EventArgs e)
    {
        try
        {
            if (comboBoxStudentGroup.SelectedIndex < 0)
            {
                throw new Exception("Имеются незаполненные поля");
            }

            dataGridViewDisciplines.EndEdit();
            dataGridViewDisciplines.CommitEdit(DataGridViewDataErrorContexts.Commit);

            var disciplines = CreateListCurriculumPlanDisciplinesFromDataGrid();
            if (disciplines.Count == 0)
            {
                throw new Exception("Не добавлено ни одной дисциплины");
            }

            _curriculumPlanRepository.CreateCurriculumPlan(CurriculumPlan.CreateOperation(
                0,
                (int)comboBoxStudentGroup.SelectedValue!,
                Convert.ToInt32(numericUpDownSemester.Value),
                disciplines));
            Close();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Ошибка при сохранении: учебный план");
            MessageBox.Show("Не удалось сохранить учебный план. Проверьте введённые данные и подключение к базе данных.", "Ошибка при сохранении",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ButtonCancel_Click(object sender, EventArgs e) => Close();

    private List<CurriculumPlanDiscipline> CreateListCurriculumPlanDisciplinesFromDataGrid()
    {
        var list = new List<CurriculumPlanDiscipline>();
        var disciplineIds = new HashSet<int>();
        foreach (DataGridViewRow row in dataGridViewDisciplines.Rows)
        {
            if (row.IsNewRow)
                continue;

            var disciplineValue = row.Cells["ColumnDiscipline"].Value;
            var lecturesValue = row.Cells["ColumnLecturesCount"].Value;
            var labsValue = row.Cells["ColumnLabsCount"].Value;

            if (disciplineValue == null || lecturesValue == null || labsValue == null)
                continue;

            var disciplineId = Convert.ToInt32(disciplineValue);
            var lecturesCount = Convert.ToInt32(lecturesValue);
            var labsCount = Convert.ToInt32(labsValue);

            if (lecturesCount < 0 || labsCount < 0)
                throw new InvalidOperationException("Количество часов не может быть отрицательным");
            if (!disciplineIds.Add(disciplineId))
                throw new InvalidOperationException("Одна и та же дисциплина указана несколько раз");

            list.Add(CurriculumPlanDiscipline.CreateElement(0, disciplineId, lecturesCount, labsCount));
        }

        return list;
    }

    private void numericUpDownSemester_ValueChanged(object sender, EventArgs e)
    {

    }
}
