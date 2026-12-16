using Creating_a_schedule_for_students.Data;
using Creating_a_schedule_for_students.Entities;
using Creating_a_schedule_for_students.Entities.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Creating_a_schedule_for_students.Repositories.Implementations
{
    internal class LessonRepository : ILessonRepository
    {
        private readonly DataContext _context;
        private readonly ILogger<LessonRepository> _logger;

        public LessonRepository(DataContext context, ILogger<LessonRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public IEnumerable<Lesson> ReadLessons(int? studentGroupId = null, int? teacherId = null,
            int? classroomId = null, int? disciplineId = null, WeekDay? weekDay = null)
        {

            _logger.LogInformation("Получение списка занятий. Группа: {GroupId}, преподаватель: {TeacherId}, аудитория: {ClassroomId}, дисциплина: {DisciplineId}, день: {WeekDay}",
                studentGroupId, teacherId, classroomId, disciplineId, weekDay);

            var query = _context.Lessons
            .Include(x => x.Classroom)
               .Include(x => x.StudentGroup)
               .Include(x => x.Teacher)
               .Include(x => x.Discipline)
               .AsNoTracking();

            if (studentGroupId.HasValue)
                query = query.Where(x => x.StudentGroupId == studentGroupId.Value);
            if (teacherId.HasValue)
                query = query.Where(x => x.TeacherId == teacherId.Value);
            if (classroomId.HasValue)
                query = query.Where(x => x.ClassroomId == classroomId.Value);
            if (disciplineId.HasValue)
                query = query.Where(x => x.DisciplineId == disciplineId.Value);
            if (weekDay.HasValue)
                query = query.Where(x => x.WeekDay == weekDay.Value);

            var lessons = query.ToList();
            _logger.LogInformation("Получено занятий: {Count}", lessons.Count);
            return lessons;
        }

        public void CreateLesson(Lesson lesson)
        {
            _logger.LogInformation("Создание занятия: {@Lesson}", lesson);
            _context.Lessons.Add(lesson);
            _context.SaveChanges();
            _logger.LogInformation("Занятие успешно создано. ID: {Id}", lesson.Id);
        }
    }
}