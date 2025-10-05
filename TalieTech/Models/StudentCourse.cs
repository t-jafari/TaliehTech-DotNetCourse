namespace TalieTech.Models
{
    public class StudentCourse
    {
        public int StudentId { get; set; }
        public Student Student { get; set; } = null!;
        public int CourseId { get; set; }
        public Course Course { get; set; } = null!;
        // Example of an additional field
        public DateTime EnrollmentDate { get; set; } = DateTime.Now;
        // Student's grade for this course (nullable if not yet assigned)
        public decimal? Grade { get; set; }
    }
}
