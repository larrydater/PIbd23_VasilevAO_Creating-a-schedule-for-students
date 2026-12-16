using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Creating_a_schedule_for_students.Entities
{
    public class CurriculumPlan
    {
        private CurriculumPlan() { }

        [Key]
        public int Id { get; private set; }

        [Required, ForeignKey(nameof(StudentGroup))]
        public int StudentGroupId { get; private set; }

        [Required]
        public int Semester { get; private set; }

        public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

        public StudentGroup? StudentGroup { get; private set; }

        public ICollection<CurriculumPlanDiscipline> CurriculumPlanDisciplines { get; private set; }
            = new List<CurriculumPlanDiscipline>();

        public static CurriculumPlan CreateOperation(int id, int studentGroupId, int semester, IEnumerable<CurriculumPlanDiscipline> curriculumPlanDisciplines)
        {
            return new CurriculumPlan
            {
                Id = id,
                StudentGroupId = studentGroupId,
                Semester = semester,
                CurriculumPlanDisciplines = curriculumPlanDisciplines?.ToList()
                    ?? new List<CurriculumPlanDiscipline>()
            };
        }
    }
}
