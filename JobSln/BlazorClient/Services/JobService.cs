using BlazorClient.Models;
using JobPortal.Data.Entities;
using System.Net.Http.Json;

namespace BlazorClient.Services
{
    public class JobService : IJobService
    {
        private readonly HttpClient _http;

        public JobService(HttpClient http)
        {
            _http = http;
        }
        public async Task<List<Job>> GetJobsAsync()
        {
            return await _http.GetFromJsonAsync<List<Job>>("job") ?? new List<Job>();
        }

        public async Task<JobListingDto?> GetPagedJobsAsync(int pageNumber, int pageSize, string? category = null)
        {
            var url = $"job/paged?pageNumber={pageNumber}&pageSize={pageSize}";
            if (!string.IsNullOrWhiteSpace(category))
            {
                url += $"&category={Uri.EscapeDataString(category)}";
            }

            return await _http.GetFromJsonAsync<JobListingDto>(url);
        }

        public async Task<bool> DeleteJobAsync(long jobId)
        {
            var response = await _http.DeleteAsync($"job/{jobId}");
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> CreateJobAsync(Job job)
        {
            try
            {
                var response = await _http.PostAsJsonAsync("job", job);

                if (response.IsSuccessStatusCode)
                {
                    return true;
                }

                else return false;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Exception in CreateJobAsync: {ex.Message}");
                return false;
            }
        }

        public async Task<Job?> GetJobByIdAsync(long id)
        {
            return await _http.GetFromJsonAsync<Job>($"job/{id}");
        }

        public async Task<bool> UpdateJobAsync(Job job)
        {
            var response = await _http.PutAsJsonAsync($"job/{job.JobID}", job);
            return response.IsSuccessStatusCode;
        }
    }
}
