using Serilog;
using Creating_a_schedule_for_students.Repositories;
using Unity;

namespace Creating_a_schedule_for_students.Forms;

public partial class FormCurriculumPlans : Form
{
    private readonly IUnityContainer _container;
    private readonly ICurriculumPlanRepository _curriculumPlanRepository;

    public FormCurriculumPlans(IUnityContainer container, ICurriculumPlanRepository curriculumPlanRepository)
    {
        InitializeComponent();
        _container = container ??
            throw new ArgumentNullException(nameof(container));
        _curriculumPlanRepository = curriculumPlanRepository ??
            throw new ArgumentNullException(nameof(curriculumPlanRepository));
    }

    private void FormCurriculumPlans_Load(object sender, EventArgs e)
    {
        try
        {
            LoadList();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Ошибка при загрузке: список учебных планов");
            MessageBox.Show("Не удалось загрузить список учебных планов. Проверьте подключение к базе данных и повторите попытку.", "Ошибка при загрузке",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ButtonAdd_Click(object sender, EventArgs e)
    {
        try
        {
            _container.Resolve<FormCurriculumPlan>().ShowDialog();
            LoadList();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Ошибка при добавлении: список учебных планов");
            MessageBox.Show("Не удалось добавить учебный план. Проверьте заполнение обязательных полей и отсутствие повторяющихся записей.", "Ошибка при добавлении",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ButtonDel_Click(object sender, EventArgs e)
    {
        if (!TryGetIdentifierFromSelectedRow(out var findId))
        {
            return;
        }

        if (MessageBox.Show("Удалить запись?", "Удаление",
            MessageBoxButtons.YesNo) != DialogResult.Yes)
        {
            return;
        }

        try
        {
            _curriculumPlanRepository.DeleteCurriculumPlan(findId);
            LoadList();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Ошибка при удалении: список учебных планов");
            MessageBox.Show("Не удалось удалить учебный план. Возможно, эта запись используется в других данных.", "Ошибка при удалении",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LoadList()
    {
        var plans = _curriculumPlanRepository.ReadCurriculumPlans();
        dataGridViewData.DataSource = plans.Select(x => new
        {
            x.Id,
            Группа = x.StudentGroup?.Name ?? x.StudentGroupId.ToString(),
            x.Semester,
            Дисциплин = x.CurriculumPlanDisciplines.Count
        }).ToList();
    }

    private bool TryGetIdentifierFromSelectedRow(out int id)
    {
        id = 0;
        if (dataGridViewData.SelectedRows.Count < 1)
        {
            MessageBox.Show("Нет выбранной записи", "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }

        id = Convert.ToInt32(dataGridViewData.SelectedRows[0].Cells["Id"].Value);
        return true;
    }
}
