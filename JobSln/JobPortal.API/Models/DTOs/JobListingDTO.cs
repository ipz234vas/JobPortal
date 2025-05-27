using JobPortal.Data.Entities;

namespace JobPortal.API.Models.DTOs
{
    public class JobListingDto
    {
        public List<Job> Jobs { get; set; }
        public PagingInfo PagingInfo { get; set; }
        public string? CurrentCategory { get; set; }
    }

}
