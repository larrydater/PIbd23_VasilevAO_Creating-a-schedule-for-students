using Creating_a_schedule_for_students.Entities.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Creating_a_schedule_for_students.Entities
{
    public class Classroom
    {
        private Classroom() { }

        [Key]
        public int Id { get; private set; }

        [Required]
        [MaxLength(50)]
        [Column(TypeName = "varchar(50)")]
        public string Number { get; private set; } = string.Empty;

        [Required]
        public int Capacity { get; private set; }

        [Required]
        public ClassroomType ClassroomType { get; private set; }

        public ICollection<Lesson> Lessons { get; private set; } = new List<Lesson>();

        public static Classroom CreateEntity(int id, string number, int capacity, ClassroomType classroomType)
        {
            return new Classroom
            {
                Id = id,
                Number = number ?? string.Empty,
                Capacity = capacity,
                ClassroomType = classroomType
            };
        }
    }
}
