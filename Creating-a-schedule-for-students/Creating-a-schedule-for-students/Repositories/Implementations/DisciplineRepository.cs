using Creating_a_schedule_for_students.Data;
using Creating_a_schedule_for_students.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Creating_a_schedule_for_students.Repositories.Implementations
{
    internal class DisciplineRepository : IDisciplineRepository
    {
        private readonly DataContext _context;
        private readonly ILogger<DisciplineRepository> _logger;

        public DisciplineRepository(DataContext context, ILogger<DisciplineRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public IEnumerable<Discipline> ReadDisciplines()
        {
            _logger.LogInformation("Получение списка дисциплин");
            var disciplines = _context.Disciplines
                .AsNoTracking()
                .ToList();
            var lessons = _context.Lessons
                .AsNoTracking()
                .ToList();
            foreach (var item in disciplines)
            {
                foreach (var lesson in lessons.Where(x => x.DisciplineId == item.Id))
                    item.Lessons.Add(lesson);
            }
            _logger.LogInformation("Получено дисциплин: {Count}", disciplines.Count);
            return disciplines;
        }

        public Discipline ReadDisciplineById(int id)
        {
            _logger.LogInformation("Поиск дисциплины с ID {Id}", id);
            var discipline = _context.Disciplines.AsNoTracking().FirstOrDefault(x => x.Id == id);
            if (discipline == null)
                _logger.LogWarning("Дисциплина с ID {Id} не найдена", id);
            else
                _logger.LogInformation("Дисциплина с ID {Id} найдена", id);
            return discipline;
        }

        public void CreateDiscipline(Discipline discipline)
        {
            _logger.LogInformation("Создание дисциплины: {@Discipline}", discipline);
            _context.Disciplines.Add(discipline);
            _context.SaveChanges();
            _logger.LogInformation("Дисциплина успешно создана. ID: {Id}", discipline.Id);
        }

        public void UpdateDiscipline(Discipline discipline)
        {
            _logger.LogInformation("Обновление дисциплины с ID {Id}", discipline.Id);
            var existing = _context.Disciplines.Find(discipline.Id);
            if (existing == null)
            {
                _logger.LogWarning("Дисциплина с ID {Id} не найдена для обновления", discipline.Id);
                return;
            }
            _context.Entry(existing).CurrentValues.SetValues(discipline);
            _context.SaveChanges();
            _logger.LogInformation("Дисциплина с ID {Id} обновлена", discipline.Id);
        }

        public void DeleteDiscipline(int id)
        {
            _logger.LogInformation("Удаление дисциплины с ID {Id}", id);
            var discipline = _context.Disciplines.Find(id);
            if (discipline == null)
            {
                _logger.LogWarning("Дисциплина с ID {Id} не найдена для удаления", id);
                return;
            }
            _context.Disciplines.Remove(discipline);
            _context.SaveChanges();
            _logger.LogInformation("Дисциплина с ID {Id} удалена", id);
        }
    }
}