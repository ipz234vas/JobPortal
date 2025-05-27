using Microsoft.AspNetCore.Identity;

namespace JobPortal.Data.Entities
{
    public class ApplicationUser : IdentityUser
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string? Category { get; set; }
    }
}
