using System.ComponentModel.DataAnnotations;

namespace TalieTech.Models
{
    public class Course
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [StringLength(150, ErrorMessage = "Maximum length is {1} characters")]
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;
        public int SubjectId { get; set; }
        // One-to-many relationship with Subject
        [Display(Name ="موضوع")]
        public Subject? Subject { get; set; } = null!;
        // Many-to-many relationship with Student
        public ICollection<StudentCourse> StudentCourses { get; set; } = new List<StudentCourse>();
    }
}
