using JobPortal.Data.Entities;

namespace BlazorClient.Models
{
    public class JobListingDto
    {
        public List<Job> Jobs { get; set; } = new();
        public PagingInfo PagingInfo { get; set; } = new();
        public string? CurrentCategory { get; set; }
    }
}
