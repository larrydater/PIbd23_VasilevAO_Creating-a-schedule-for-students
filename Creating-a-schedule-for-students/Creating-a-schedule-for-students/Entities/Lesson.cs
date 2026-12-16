using Creating_a_schedule_for_students.Entities.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Creating_a_schedule_for_students.Entities
{
    public class Lesson
    {
        private Lesson() { }

        [Key]
        public int Id { get; private set; }

        [Required, ForeignKey(nameof(Classroom))]
        public int ClassroomId { get; private set; }

        [Required, ForeignKey(nameof(StudentGroup))]
        public int StudentGroupId { get; private set; }

        [Required, ForeignKey(nameof(Teacher))]
        public int TeacherId { get; private set; }

        [Required, ForeignKey(nameof(Discipline))]
        public int DisciplineId { get; private set; }

        [Required]
        public LessonType LessonType { get; private set; }

        [Required]
        public WeekDay WeekDay { get; private set; }

        [Required]
        public int PairNumber { get; private set; }

        public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

        public Classroom? Classroom { get; private set; }
        public StudentGroup? StudentGroup { get; private set; }
        public Teacher? Teacher { get; private set; }
        public Discipline? Discipline { get; private set; }

        public static Lesson CreateOperation(int id, int classroomId, int studentGroupId, int teacherId, int disciplineId, LessonType lessonType, WeekDay weekDay, int pairNumber)
        {
            return new Lesson
            {
                Id = id,
                ClassroomId = classroomId,
                StudentGroupId = studentGroupId,
                TeacherId = teacherId,
                DisciplineId = disciplineId,
                LessonType = lessonType,
                WeekDay = weekDay,
                PairNumber = pairNumber
            };
        }
    }
}
