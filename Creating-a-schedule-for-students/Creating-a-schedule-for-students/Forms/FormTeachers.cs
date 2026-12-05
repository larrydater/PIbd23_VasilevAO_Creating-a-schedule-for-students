using Serilog;
using Creating_a_schedule_for_students.Repositories;
using Unity;

namespace Creating_a_schedule_for_students.Forms;

public partial class FormTeachers : Form
{
    private readonly IUnityContainer _container;
    private readonly ITeacherRepository _teacherRepository;

    public FormTeachers(IUnityContainer container, ITeacherRepository teacherRepository)
    {
        InitializeComponent();
        _container = container ??
            throw new ArgumentNullException(nameof(container));
        _teacherRepository = teacherRepository ??
            throw new ArgumentNullException(nameof(teacherRepository));
    }

    private void FormTeachers_Load(object sender, EventArgs e)
    {
        try
        {
            LoadList();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Ошибка при загрузке: список преподавателей");
            MessageBox.Show("Не удалось загрузить список преподавателей. Проверьте подключение к базе данных и повторите попытку.", "Ошибка при загрузке",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ButtonAdd_Click(object sender, EventArgs e)
    {
        try
        {
            _container.Resolve<FormTeacher>().ShowDialog();
            LoadList();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Ошибка при добавлении: список преподавателей");
            MessageBox.Show("Не удалось добавить преподавателя. Проверьте заполнение обязательных полей и отсутствие повторяющихся записей.", "Ошибка при добавлении",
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
            var form = _container.Resolve<FormTeacher>();
            form.Id = findId;
            form.ShowDialog();
            LoadList();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Ошибка при изменении: список преподавателей");
            MessageBox.Show("Не удалось изменить преподавателя. Проверьте введённые данные и повторите попытку.", "Ошибка при изменении",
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
            _teacherRepository.DeleteTeacher(findId);
            LoadList();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Ошибка при удалении: список преподавателей");
            MessageBox.Show("Не удалось удалить преподавателя. Возможно, эта запись используется в других данных.", "Ошибка при удалении",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LoadList()
    {
        dataGridViewData.AutoGenerateColumns = true;
        dataGridViewData.DataSource = _teacherRepository.ReadTeachers()
            .Select(x => new
            {
                x.Id,
                x.Name,
                x.TeacherPost,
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
