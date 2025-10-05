using System.ComponentModel.DataAnnotations;
using TalieTech.Controllers;

namespace TalieTech.Models
{
    public class Student
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "First name is required")]
        [StringLength(100, ErrorMessage = "Maximum length is {1} characters")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Last name is required")]
        public string LastName { get; set; }

        [Range(1, 20, ErrorMessage = "The entered number is not valid")]
        public int ChildOrder { get; set; }

        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string? Email { get; set; }

        [RegularExpression(@"^09\d{9}$", ErrorMessage = "Invalid mobile number")]
        public string Mobile { get; set; }

        [DataType(DataType.Date, ErrorMessage = "Invalid birth date")]
        public DateTime? BirthDate { get; set; }

        // Many-to-many relationship with Course
        public ICollection<StudentCourse> StudentCourses { get; set; } = new List<StudentCourse>();
        // Concurrency control
        [Timestamp]
        public byte[]? RowVersion { get; set; }
        // For soft delete
        public bool IsDeleted { get; set; } = false;

    }
}
