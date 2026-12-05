using Serilog;
using Creating_a_schedule_for_students.Repositories;
using Unity;

namespace Creating_a_schedule_for_students.Forms;

public partial class FormStudentGroups : Form
{
    private readonly IUnityContainer _container;
    private readonly IStudentGroupRepository _studentGroupRepository;

    public FormStudentGroups(IUnityContainer container, IStudentGroupRepository studentGroupRepository)
    {
        InitializeComponent();
        _container = container ??
            throw new ArgumentNullException(nameof(container));
        _studentGroupRepository = studentGroupRepository ??
            throw new ArgumentNullException(nameof(studentGroupRepository));
    }

    private void FormStudentGroups_Load(object sender, EventArgs e)
    {
        try
        {
            LoadList();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Ошибка при загрузке: список учебных групп");
            MessageBox.Show("Не удалось загрузить список учебных групп. Проверьте подключение к базе данных и повторите попытку.", "Ошибка при загрузке",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ButtonAdd_Click(object sender, EventArgs e)
    {
        try
        {
            _container.Resolve<FormStudentGroup>().ShowDialog();
            LoadList();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Ошибка при добавлении: список учебных групп");
            MessageBox.Show("Не удалось добавить учебную группу. Проверьте заполнение обязательных полей и отсутствие повторяющихся записей.", "Ошибка при добавлении",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ButtonUpd_Click(object sender, EventArgs e)
    {
        if (!TryGetIdentifierFromSelectedRow(out var findId))
        {
            return;
        }

        try
        {
            var form = _container.Resolve<FormStudentGroup>();
            form.Id = findId;
            form.ShowDialog();
            LoadList();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Ошибка при изменении: список учебных групп");
            MessageBox.Show("Не удалось изменить учебную группу. Проверьте введённые данные и повторите попытку.", "Ошибка при изменении",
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
            _studentGroupRepository.DeleteStudentGroup(findId);
            LoadList();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Ошибка при удалении: список учебных групп");
            MessageBox.Show("Не удалось удалить учебную группу. Возможно, эта запись используется в других данных.", "Ошибка при удалении",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LoadList()
    {
        dataGridViewData.AutoGenerateColumns = true;
        dataGridViewData.DataSource = _studentGroupRepository.ReadStudentGroups()
            .Select(x => new
            {
                x.Id,
                x.Name,
                x.Course,
                x.StudentsCount,
                LessonsCount = x.Lessons?.Count ?? 0
            })
            .ToList();

        if (dataGridViewData.Columns["LessonsCount"] != null)
            dataGridViewData.Columns["LessonsCount"].HeaderText = "Количество занятий";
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
