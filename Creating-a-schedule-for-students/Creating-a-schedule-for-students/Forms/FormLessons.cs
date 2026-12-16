using Serilog;

using Creating_a_schedule_for_students.Repositories;
using Unity;

namespace Creating_a_schedule_for_students.Forms;

public partial class FormLessons : Form
{
    private readonly IUnityContainer _container;
    private readonly ILessonRepository _lessonRepository;

    public FormLessons(IUnityContainer container, ILessonRepository lessonRepository)
    {
        InitializeComponent();
        _container = container ??
            throw new ArgumentNullException(nameof(container));
        _lessonRepository = lessonRepository ??
            throw new ArgumentNullException(nameof(lessonRepository));
    }

    private void FormLessons_Load(object sender, EventArgs e)
    {
        try
        {
            LoadList();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Ошибка при загрузке: список занятий");
            MessageBox.Show("Не удалось загрузить список занятий. Проверьте подключение к базе данных и повторите попытку.", "Ошибка при загрузке",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ButtonAdd_Click(object sender, EventArgs e)
    {
        try
        {
            _container.Resolve<FormLesson>().ShowDialog();
            LoadList();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Ошибка при добавлении: список занятий");
            MessageBox.Show("Не удалось добавить занятие. Проверьте заполнение обязательных полей и отсутствие повторяющихся записей.", "Ошибка при добавлении",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LoadList()
    {
        var lessons = _lessonRepository.ReadLessons();

        dataGridViewData.DataSource = lessons.Select(x => new
        {
            x.Id,
            Classroom = x.Classroom?.Number,
            StudentGroup = x.StudentGroup?.Name,
            Teacher = x.Teacher?.Name,
            Discipline = x.Discipline?.Name,
            x.LessonType,
            x.WeekDay,
            x.PairNumber
        }).ToList();
    }
}
