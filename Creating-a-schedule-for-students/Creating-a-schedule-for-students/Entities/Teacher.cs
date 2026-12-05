using Creating_a_schedule_for_students.Entities.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Creating_a_schedule_for_students.Entities
{
    public class Teacher
    {
        private Teacher() { }

        [Key]
        public int Id { get; private set; }

        [Required]
        [MaxLength(100)]
        [Column(TypeName = "varchar(100)")]
        public string Name { get; private set; } = string.Empty;

        [Required]
        public TeacherPost TeacherPost { get; private set; }

        public ICollection<Lesson> Lessons { get; private set; } = new List<Lesson>();

        public static Teacher CreateEntity(int id, string Name, TeacherPost teacherPost)
        {
            return new Teacher
            {
                Id = id,
                Name = Name ?? string.Empty,
                TeacherPost = teacherPost
            };
        }
    }
}
