using System.ComponentModel.DataAnnotations;

namespace TalieTech.Models
{
    public class Student
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "First name is required")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Last name is required")]
        public string LastName { get; set; }

        [Range(1, 20, ErrorMessage = "The entered number is not valid")]
        public int ChildOrder { get; set; }

        [RegularExpression(@"^09\d{9}$", ErrorMessage = "Invalid mobile number")]
        public string Mobile { get; set; }

        [DataType(DataType.Date, ErrorMessage = "Invalid birth date")]
        public DateTime? BirthDate { get; set; }

    }
}
