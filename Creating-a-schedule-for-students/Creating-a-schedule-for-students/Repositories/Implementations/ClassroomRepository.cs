
using Creating_a_schedule_for_students.Data;
using Creating_a_schedule_for_students.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Creating_a_schedule_for_students.Repositories.Implementations
{
    internal class ClassroomRepository : IClassroomRepository
    {
        private readonly DataContext _context;
        private readonly ILogger<ClassroomRepository> _logger;

        public ClassroomRepository(
            DataContext context,
            ILogger<ClassroomRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public IEnumerable<Classroom> ReadClassrooms()
        {
            _logger.LogInformation("Получение списка аудиторий");
            var classrooms = _context.Classrooms
                .AsNoTracking()
                .ToList();
            var lessons = _context.Lessons
                .AsNoTracking()
                .ToList();
            foreach (var item in classrooms)
            {
                foreach (var lesson in lessons.Where(x => x.ClassroomId == item.Id))
                    item.Lessons.Add(lesson);
            }
            _logger.LogInformation("Получено аудиторий: {Count}", classrooms.Count);
            return classrooms;
        }

        public Classroom ReadClassroomById(int id)
        {
            _logger.LogInformation("Поиск аудитории с ID {Id}", id);
            var classroom = _context.Classrooms
                .AsNoTracking()
                .FirstOrDefault(x => x.Id == id);
            if (classroom == null)
                _logger.LogWarning("Аудитория с ID {Id} не найдена", id);
            else
                _logger.LogInformation("Аудитория с ID {Id} найдена", id);
            return classroom;
        }

        public void CreateClassroom(Classroom classroom)
        {
            _logger.LogInformation("Создание аудитории: {@Classroom}", classroom);
            _context.Classrooms.Add(classroom);
            _context.SaveChanges();
            _logger.LogInformation("Аудитория успешно создана. ID: {Id}", classroom.Id);
        }

        public void UpdateClassroom(Classroom classroom)
        {
            _logger.LogInformation("Обновление аудитории с ID {Id}", classroom.Id);
            var existing = _context.Classrooms.Find(classroom.Id);
            if (existing == null)
            {
                _logger.LogWarning(
                    "Аудитория с ID {Id} не найдена для обновления",
                    classroom.Id);
                return;
            }
            _context.Entry(existing).CurrentValues.SetValues(classroom);
            _context.SaveChanges();
            _logger.LogInformation("Аудитория с ID {Id} обновлена", classroom.Id);
        }
        public void DeleteClassroom(int id)
        {
            _logger.LogInformation("Удаление аудитории с ID {Id}", id);
            var classroom = _context.Classrooms.Find(id);
            if (classroom == null)
            {
                _logger.LogWarning(
                    "Аудитория с ID {Id} не найдена для удаления", id);
                return;
            }
            _context.Classrooms.Remove(classroom);
            _context.SaveChanges();
            _logger.LogInformation("Аудитория с ID {Id} удалена", id);
        }
    }
}
