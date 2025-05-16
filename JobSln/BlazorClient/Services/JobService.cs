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
    }
}
