using Microsoft.AspNetCore.Identity;

namespace DosyaPortali.Models
{
    public class AppUser : IdentityUser<int>
    {
        public string FullName { get; set; } = string.Empty;

        public string? PhotoUrl { get; set; }
    }
}