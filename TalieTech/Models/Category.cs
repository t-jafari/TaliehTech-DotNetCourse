using System.ComponentModel.DataAnnotations;

namespace TalieTech.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } = null!;
        // One-to-many relationship with Subject
        public ICollection<Subject> Subjects { get; set; } = new List<Subject>();
        
    }
}
