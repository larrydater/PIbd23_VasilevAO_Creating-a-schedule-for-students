using Creating_a_schedule_for_students.Data;
using Creating_a_schedule_for_students.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Creating_a_schedule_for_students.Repositories.Implementations
{
    internal class CurriculumPlanRepository : ICurriculumPlanRepository
    {
        private readonly DataContext _context;
        private readonly ILogger<CurriculumPlanRepository> _logger;

        public CurriculumPlanRepository(DataContext context, ILogger<CurriculumPlanRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public IEnumerable<CurriculumPlan> ReadCurriculumPlans(int? studentGroupId = null, int? semester = null)
        {
            _logger.LogInformation("Получение учебных планов. Группа: {GroupId}, семестр: {Semester}",
                studentGroupId, semester);

            var query = _context.CurriculumPlans
                .Include(x => x.StudentGroup)
                .Include(x => x.CurriculumPlanDisciplines)
                    .ThenInclude(x => x.Discipline)
                .AsNoTracking();

            if (studentGroupId.HasValue)
                query = query.Where(x => x.StudentGroupId == studentGroupId.Value);
            if (semester.HasValue)
                query = query.Where(x => x.Semester == semester.Value);

            var plans = query.ToList();
            _logger.LogInformation("Получено учебных планов: {Count}", plans.Count);
            return plans;
        }

        public void CreateCurriculumPlan(CurriculumPlan curriculumPlan)
        {
            _logger.LogInformation("Создание учебного плана: {@CurriculumPlan}", curriculumPlan);
            using var transaction = _context.Database.BeginTransaction();

            try
            {
                _context.CurriculumPlans.Add(curriculumPlan);
                _context.SaveChanges();
                transaction.Commit();
                _logger.LogInformation("Учебный план успешно создан. ID: {Id}", curriculumPlan.Id);
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                _logger.LogError(ex, "Ошибка при создании учебного плана");
                throw;
            }
        }

        public void DeleteCurriculumPlan(int id)
        {
            _logger.LogInformation("Удаление учебного плана с ID {Id}", id);
            var plan = _context.CurriculumPlans.Find(id);
            if (plan == null)
            {
                _logger.LogWarning("Учебный план с ID {Id} не найден для удаления", id);
                return;
            }
            _context.CurriculumPlans.Remove(plan);
            _context.SaveChanges();
            _logger.LogInformation("Учебный план с ID {Id} удалён", id);
        }
    }
}