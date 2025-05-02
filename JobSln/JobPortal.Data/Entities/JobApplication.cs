using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace JobPortal.Data.Entities
{
    public class JobApplication
    {
        public long? JobApplicationID { get; set; }

        [Required(ErrorMessage = "Job ID is required.")]
        public long JobID { get; set; }

        [Required(ErrorMessage = "Full name is required.")]
        [StringLength(100)]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Phone number is required.")]
        [Phone(ErrorMessage = "Invalid phone number format.")]
        [StringLength(20)]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "Email address is required.")]
        [EmailAddress(ErrorMessage = "Invalid email address format.")]
        public string Email { get; set; }

        [Url(ErrorMessage = "Invalid LinkedIn URL format.")]
        public string? LinkedInUrl { get; set; }

        [Url(ErrorMessage = "Invalid resume URL format.")]
        public string? ResumeUrl { get; set; }

        [StringLength(3000)]
        public string? CoverLetter { get; set; }

        [StringLength(3000)]
        public string? Experience { get; set; }

        [StringLength(2000)]
        public string? Skills { get; set; }

        [JsonIgnore]
        public Job? Job { get; set; }
    }
}
