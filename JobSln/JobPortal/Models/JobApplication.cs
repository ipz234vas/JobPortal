using System.Text.Json.Serialization;

namespace JobPortal.Models
{
    public class JobApplication
    {
        public long? JobApplicationID { get; set; }
        public long JobID { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string? LinkedInUrl { get; set; }
        public string? ResumeUrl { get; set; }
        public string? CoverLetter { get; set; }
        public string? Experience { get; set; }
        public string? Skills { get; set; }
        [JsonIgnore]
        public Job? Job { get; set; }
    }
}
