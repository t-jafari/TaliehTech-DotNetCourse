using Microsoft.AspNetCore.Identity;

namespace TalieTech.Models.Identity
{
    public class ApplicationUser:IdentityUser
    {
        public string? FullName { get; set; }
    }
}
