using BlazorClient.Models;
using JobPortal.Data.Entities;

namespace BlazorClient.Services
{
    public interface IJobService
    {
        Task<List<Job>> GetJobsAsync();
        Task<JobListingDto?> GetPagedJobsAsync(int pageNumber, int pageSize, string? category = null);
    }
}