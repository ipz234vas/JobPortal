using JobPortal.Data.Constants;
using System.ComponentModel.DataAnnotations;

namespace JobPortal.API.Models.DTOs
{
    public class RegisterDto
    {

        [Required]
        [Display(Name = "First Name")]
        public string FirstName { get; set; }

        [Required]
        [Display(Name = "Last Name")]
        public string LastName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Required]
        public string Role { get; set; } = RoleNames.Candidate;
    }
}
