using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Creating_a_schedule_for_students.Entities
{
    public class StudentGroup
    {
        private StudentGroup() { }

        [Key]
        public int Id { get; private set; }

        [Required]
        [MaxLength(100)]
        [Column(TypeName = "varchar(100)")]
        public string Name { get; private set; } = string.Empty;

        [Required]
        public int Course { get; private set; }

        [Required]
        public int StudentsCount { get; private set; }

        public ICollection<Lesson> Lessons { get; private set; } = new List<Lesson>();
        public ICollection<CurriculumPlan> CurriculumPlans { get; private set; } = new List<CurriculumPlan>();

        public static StudentGroup CreateEntity(int id, string name, int course, int studentsCount)
        {
            return new StudentGroup
            {
                Id = id,
                Name = name ?? string.Empty,
                Course = course,
                StudentsCount = studentsCount
            };
        }
    }
}
