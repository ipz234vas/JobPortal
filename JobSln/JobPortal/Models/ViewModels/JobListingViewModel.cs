using JobPortal.Data.Entities;

namespace JobPortal.Models.ViewModels
{
    public class JobListingViewModel
    {
        public IEnumerable<Job> Jobs { get; set; }
        public PagingInfo PagingInfo { get; set; }
        public string? CurrentCategory { get; set; }
    }
}
