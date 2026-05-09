using Microsoft.AspNetCore.Identity;

namespace Shopping.Models
{
    public class AppUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
    }
}
