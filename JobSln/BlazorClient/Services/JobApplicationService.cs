using JobPortal.Data.Entities;
using System.Net.Http.Json;

namespace BlazorClient.Services
{
    public class JobApplicationService : IJobApplicationService
    {
        private readonly HttpClient _http;

        public JobApplicationService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<JobApplication>> GetJobApplicationsAsync()
        {
            return await _http.GetFromJsonAsync<List<JobApplication>>("jobapplication")
                   ?? new List<JobApplication>();
        }

        public async Task<List<JobApplication>> GetJobApplicationsWithJobAsync()
        {
            var applications = await _http.GetFromJsonAsync<List<JobApplication>>("jobapplication")
                                ?? new List<JobApplication>();

            var jobs = await _http.GetFromJsonAsync<List<Job>>("job")
                        ?? new List<Job>();

            var jobMap = jobs.ToDictionary(j => j.JobID);

            foreach (var app in applications)
            {
                if (jobMap.TryGetValue(app.JobID, out var job))
                {
                    app.Job = job;
                }
            }

            return applications;
        }


        public async Task<JobApplication?> GetJobApplicationByIdAsync(long id)
        {
            return await _http.GetFromJsonAsync<JobApplication?>($"jobapplication/{id}");
        }

        public async Task<bool> CreateJobApplicationAsync(JobApplication job)
        {
            var response = await _http.PostAsJsonAsync("jobapplication", job);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateJobApplicationAsync(JobApplication job)
        {
            var response = await _http.PutAsJsonAsync($"jobapplication/{job.JobApplicationID}", job);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteJobApplicationAsync(long id)
        {
            var response = await _http.DeleteAsync($"jobapplication/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}
