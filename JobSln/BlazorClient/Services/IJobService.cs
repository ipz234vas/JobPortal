using BlazorClient.Models;
using JobPortal.Data.Entities;

namespace BlazorClient.Services
{
    public interface IJobService
    {
        Task<bool> CreateJobAsync(Job job);
        Task<bool> DeleteJobAsync(long jobId);
        Task<Job?> GetJobByIdAsync(long id);
        Task<List<Job>> GetJobsAsync();
        Task<JobListingDto?> GetPagedJobsAsync(int pageNumber, int pageSize, string? category = null);
        Task<bool> UpdateJobAsync(Job job);
    }
}