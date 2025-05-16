using JobPortal.Data.Entities;
using System.Net.Http.Json;
using static System.Net.WebRequestMethods;

namespace BlazorClient.Services
{
    public class JobApplicationService : IJobApplicationService
    {
        private readonly HttpClient _http;

        public JobApplicationService(HttpClient http)
        {
            _http = http;
        }

        public Task<bool> CreateJobApplicationAsync(JobApplication job)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteJobApplicationAsync(long Id)
        {
            throw new NotImplementedException();
        }

        public Task<JobApplication?> GetJobApplicationByIdAsync(long id)
        {
            throw new NotImplementedException();
        }

        public async Task<List<JobApplication>> GetJobApplicationsAsync()
        {
            return await _http.GetFromJsonAsync<List<JobApplication>>("jobapplication") ?? new List<JobApplication>();
        }

        public Task<bool> UpdateJobApplicationAsync(JobApplication job)
        {
            throw new NotImplementedException();
        }
    }
}
