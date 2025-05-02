using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JobPortal.Data.Entities
{
    public class Job
    {
        public long? JobID { get; set; }

        [Required(ErrorMessage = "Job title is required.")]
        [StringLength(100)]
        public string Title { get; set; }

        [Required(ErrorMessage = "Job description is required.")]
        [StringLength(1000)]
        public string Description { get; set; }

        [Required(ErrorMessage = "Company name is required.")]
        [StringLength(100)]
        public string Company { get; set; }

        [Required(ErrorMessage = "Job location is required.")]
        [StringLength(100)]
        public string Location { get; set; }

        public DateTime PostedDate { get; set; } = DateTime.UtcNow;

        [Range(0, 1_000_000)]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal? Salary { get; set; }

        [Required(ErrorMessage = "Employment type is required.")]
        [StringLength(50)]
        public string EmploymentType { get; set; }

        [Required(ErrorMessage = "Experience level is required.")]
        [StringLength(50)]
        public string ExperienceLevel { get; set; }

        [Required(ErrorMessage = "Job category is required.")]
        [StringLength(50)]
        public string Category { get; set; }

        public ICollection<JobApplication>? JobApplications { get; set; }
    }
}
