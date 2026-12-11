using System.ComponentModel.DataAnnotations;

namespace StudentMVCLab.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Course { get; set; } = string.Empty; // e.g., BSIT, BSCS

        [Range(15, 100)]
        public int Age { get; set; }

        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }
}