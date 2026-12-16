using Creating_a_schedule_for_students.Data;
using Creating_a_schedule_for_students.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Creating_a_schedule_for_students.Repositories.Implementations
{
    internal class StudentGroupRepository : IStudentGroupRepository
    {
        private readonly DataContext _context;
        private readonly ILogger<StudentGroupRepository> _logger;

        public StudentGroupRepository(DataContext context, ILogger<StudentGroupRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public IEnumerable<StudentGroup> ReadStudentGroups()
        {
            _logger.LogInformation("Получение списка учебных групп");
            var groups = _context.StudentGroups
                .AsNoTracking()
                .ToList();
            var lessons = _context.Lessons
                .AsNoTracking()
                .ToList();
            foreach (var item in groups)
            {
                foreach (var lesson in lessons.Where(x => x.StudentGroupId == item.Id))
                    item.Lessons.Add(lesson);
            }
            _logger.LogInformation("Получено учебных групп: {Count}", groups.Count);
            return groups;
        }

        public StudentGroup ReadStudentGroupById(int id)
        {
            _logger.LogInformation("Поиск учебной группы с ID {Id}", id);
            var group = _context.StudentGroups.AsNoTracking().FirstOrDefault(x => x.Id == id);
            if (group == null)
                _logger.LogWarning("Учебная группа с ID {Id} не найдена", id);
            else
                _logger.LogInformation("Учебная группа с ID {Id} найдена", id);
            return group;
        }

        public void CreateStudentGroup(StudentGroup studentGroup)
        {
            _logger.LogInformation("Создание учебной группы: {@StudentGroup}", studentGroup);
            _context.StudentGroups.Add(studentGroup);
            _context.SaveChanges();
            _logger.LogInformation("Учебная группа успешно создана. ID: {Id}", studentGroup.Id);
        }

        public void UpdateStudentGroup(StudentGroup studentGroup)
        {
            _logger.LogInformation("Обновление учебной группы с ID {Id}", studentGroup.Id);
            var existing = _context.StudentGroups.Find(studentGroup.Id);
            if (existing == null)
            {
                _logger.LogWarning("Учебная группа с ID {Id} не найдена для обновления", studentGroup.Id);
                return;
            }
            _context.Entry(existing).CurrentValues.SetValues(studentGroup);
            _context.SaveChanges();
            _logger.LogInformation("Учебная группа с ID {Id} обновлена", studentGroup.Id);
        }

        public void DeleteStudentGroup(int id)
        {
            _logger.LogInformation("Удаление учебной группы с ID {Id}", id);
            var group = _context.StudentGroups.Find(id);
            if (group == null)
            {
                _logger.LogWarning("Учебная группа с ID {Id} не найдена для удаления", id);
                return;
            }
            _context.StudentGroups.Remove(group);
            _context.SaveChanges();
            _logger.LogInformation("Учебная группа с ID {Id} удалена", id);
        }
    }
}