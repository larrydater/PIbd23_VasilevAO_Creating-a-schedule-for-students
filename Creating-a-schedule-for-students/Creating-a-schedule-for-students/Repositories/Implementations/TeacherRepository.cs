using Creating_a_schedule_for_students.Data;
using Creating_a_schedule_for_students.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Creating_a_schedule_for_students.Repositories.Implementations
{
    internal class TeacherRepository : ITeacherRepository
    {
        private readonly DataContext _context;
        private readonly ILogger<TeacherRepository> _logger;

        public TeacherRepository(DataContext context, ILogger<TeacherRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public IEnumerable<Teacher> ReadTeachers()
        {
            _logger.LogInformation("Получение списка преподавателей");
            var teachers = _context.Teachers
                .AsNoTracking()
                .ToList();
            var lessons = _context.Lessons
                .AsNoTracking()
                .ToList();
            foreach (var item in teachers)
            {
                foreach (var lesson in lessons.Where(x => x.TeacherId == item.Id))
                    item.Lessons.Add(lesson);
            }
            _logger.LogInformation("Получено преподавателей: {Count}", teachers.Count);
            return teachers;
        }

        public Teacher ReadTeacherById(int id)
        {
            _logger.LogInformation("Поиск преподавателя с ID {Id}", id);
            var teacher = _context.Teachers.AsNoTracking().FirstOrDefault(x => x.Id == id);
            if (teacher == null)
                _logger.LogWarning("Преподаватель с ID {Id} не найден", id);
            else
                _logger.LogInformation("Преподаватель с ID {Id} найден", id);
            return teacher;
        }

        public void CreateTeacher(Teacher teacher)
        {
            _logger.LogInformation("Создание преподавателя: {@Teacher}", teacher);
            _context.Teachers.Add(teacher);
            _context.SaveChanges();
            _logger.LogInformation("Преподаватель успешно создан. ID: {Id}", teacher.Id);
        }

        public void UpdateTeacher(Teacher teacher)
        {
            _logger.LogInformation("Обновление преподавателя с ID {Id}", teacher.Id);
            var existing = _context.Teachers.Find(teacher.Id);
            if (existing == null)
            {
                _logger.LogWarning("Преподаватель с ID {Id} не найден для обновления", teacher.Id);
                return;
            }
            _context.Entry(existing).CurrentValues.SetValues(teacher);
            _context.SaveChanges();
            _logger.LogInformation("Преподаватель с ID {Id} обновлён", teacher.Id);
        }

        public void DeleteTeacher(int id)
        {
            _logger.LogInformation("Удаление преподавателя с ID {Id}", id);
            var teacher = _context.Teachers.Find(id);
            if (teacher == null)
            {
                _logger.LogWarning("Преподаватель с ID {Id} не найден для удаления", id);
                return;
            }
            _context.Teachers.Remove(teacher);
            _context.SaveChanges();
            _logger.LogInformation("Преподаватель с ID {Id} удалён", id);
        }
    }
}