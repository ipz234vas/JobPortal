using System.ComponentModel.DataAnnotations.Schema;

namespace JobPortal.Models
{
	public class Job
	{
		public long? JobID { get; set; }
		public string Title { get; set; }
		public string Description { get; set; }
		public string Company { get; set; }
		public string Location { get; set; }
		public DateTime PostedDate { get; set; }

		[Column(TypeName = "decimal(18, 2)")]
		public decimal? Salary { get; set; }
        public string EmploymentType { get; set; } 
        public string ExperienceLevel { get; set; } 
        public string Category { get; set; }
        public ICollection<JobApplication>? JobApplications { get; set; }
    }
}