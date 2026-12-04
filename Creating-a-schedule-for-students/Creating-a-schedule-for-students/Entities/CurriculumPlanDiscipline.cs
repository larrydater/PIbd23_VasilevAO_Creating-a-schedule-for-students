using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Creating_a_schedule_for_students.Entities
{
    public class CurriculumPlanDiscipline
    {
        private CurriculumPlanDiscipline() { }

        [Key]
        public int Id { get; private set; }

        [Required, ForeignKey(nameof(CurriculumPlan))]
        public int CurriculumPlanId { get; private set; }

        [Required, ForeignKey(nameof(Discipline))]
        public int DisciplineId { get; private set; }

        [Required]
        public int LecturesCount { get; private set; }

        [Required]
        public int LabsCount { get; private set; }

        public CurriculumPlan? CurriculumPlan { get; private set; }
        public Discipline? Discipline { get; private set; }

        public static CurriculumPlanDiscipline CreateElement(int id, int disciplineId, int lecturesCount, int labsCount)
        {
            return new CurriculumPlanDiscipline
            {
                Id = id,
                DisciplineId = disciplineId,
                LecturesCount = lecturesCount,
                LabsCount = labsCount
            };
        }
    }
}
