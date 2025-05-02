using System.ComponentModel.DataAnnotations;

namespace JobPortal.Models.ViewModels
{
    public class ForgotPasswordViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
    }
}
