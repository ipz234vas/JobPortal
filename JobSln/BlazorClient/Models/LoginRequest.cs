using System.ComponentModel.DataAnnotations;

namespace BlazorClient.Models
{
    public class LoginRequest
    {
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Password must be at least 8 characters")]
        [RegularExpression("(?=.*[A-Z])(?=.*[0-9]).*",
            ErrorMessage = "Password must contain at least one uppercase letter and one digit")]
        public string Password { get; set; } = string.Empty;
    }
}