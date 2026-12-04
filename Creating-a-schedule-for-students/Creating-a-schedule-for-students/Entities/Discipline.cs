using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Creating_a_schedule_for_students.Entities
{
    public class Discipline
    {
        private Discipline() { }

        [Key]
        public int Id { get; private set; }

        [Required]
        [MaxLength(250)]
        [Column(TypeName = "varchar(250)")]
        public string Name { get; private set; } = string.Empty;

        public ICollection<Lesson> Lessons { get; private set; } = new List<Lesson>();
        public ICollection<CurriculumPlanDiscipline> CurriculumPlanDisciplines { get; private set; } = new List<CurriculumPlanDiscipline>();

        public static Discipline CreateEntity(int id, string name)
        {
            return new Discipline
            {
                Id = id,
                Name = name ?? string.Empty,
            };
        }
    }
}
