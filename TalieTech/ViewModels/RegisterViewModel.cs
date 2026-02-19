using System.ComponentModel.DataAnnotations;

namespace TalieTech.ViewModels
{
    public class RegisterViewModel
    {
        public string FullName { get; set; }

        [Required]
        public string Email { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}
