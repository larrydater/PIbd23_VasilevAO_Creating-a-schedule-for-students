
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
            MessageBox.Show(ex.Message, "Ошибка при загрузке",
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
            MessageBox.Show(ex.Message, "Ошибка при добавлении",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LoadList()
    {
        var lessons = _lessonRepository.ReadLessons();

        dataGridViewData.DataSource = lessons.Select(x => new
        {
            x.Id,
            Аудитория = x.Classroom?.Number,
            Группа = x.StudentGroup?.Name,
            Преподаватель = x.Teacher?.Name,
            Дисциплина = x.Discipline?.Name,
            ТипЗанятия = x.LessonType,
            ДеньНедели = x.WeekDay,
            НомерПары = x.PairNumber
        }).ToList();
    }
}
