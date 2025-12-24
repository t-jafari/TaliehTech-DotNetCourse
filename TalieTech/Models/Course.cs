using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TalieTech.Models
{
    public class Course
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [StringLength(150, ErrorMessage = "Maximum length is {1} characters")]
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string? ImagePath { get; set; } // مسیر ذخیره‌شده در دیتابیس

        [NotMapped] // این فیلد در دیتابیس ذخیره نمی‌شود
        public IFormFile? ImageFile { get; set; } // فایل آپلودی از فرم
        public int Price { get; set; }          // قیمت
        public int DurationHours { get; set; }  // مدت (ساعت)
        public string Level { get; set; }       // سطح
        public DateTime? StartDate { get; set; }   // شروع دوره
        public string Language { get; set; }    // زبان

        public int SubjectId { get; set; }
        // One-to-many relationship with Subject
        [Display(Name ="موضوع")]
        public Subject? Subject { get; set; } = null!;
        // Many-to-many relationship with Student
        public ICollection<StudentCourse> StudentCourses { get; set; } = new List<StudentCourse>();
    }
}
