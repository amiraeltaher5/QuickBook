using Microsoft.AspNetCore.Identity;

namespace QuickBookPro.Models
{
    public class AppUser : IdentityUser
    {
        public string? Address { get; set; }
        public bool IsBlocked { get; set; } = false;
    }
}