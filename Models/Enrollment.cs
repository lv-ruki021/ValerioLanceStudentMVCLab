using System.ComponentModel.DataAnnotations;

namespace StudentMVCLab.Models
{
    public class Enrollment
    {
        public int Id { get; set; }

        [Display(Name = "Student")]
        public int StudentId { get; set; }
        public Student? Student { get; set; }

        [Display(Name = "Course")]
        public int CourseId { get; set; }
        public Course? Course { get; set; }
    }
}