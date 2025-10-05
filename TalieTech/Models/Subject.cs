
using System.ComponentModel.DataAnnotations;

namespace TalieTech.Models
{
    public class Subject
    {
        public int Id { get; set; }
        [Required, StringLength(100)]
        public string Name { get; set; } = null!;
        public int CategoryId { get; set; }
        public Category? Category { get; set; }
        public ICollection<Course> Courses { get; set; } = new List<Course>();
    }
}
