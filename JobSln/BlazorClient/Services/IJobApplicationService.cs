using JobPortal.Data.Entities;

namespace BlazorClient.Services
{
    public interface IJobApplicationService
    {
        Task<bool> CreateJobApplicationAsync(JobApplication job);
        Task<bool> DeleteJobApplicationAsync(long Id);
        Task<List<JobApplication>> GetJobApplicationsAsync();
        Task<JobApplication?> GetJobApplicationByIdAsync(long id);
        Task<bool> UpdateJobApplicationAsync(JobApplication job);
        Task<List<JobApplication>> GetJobApplicationsWithJobAsync();
    }
}
