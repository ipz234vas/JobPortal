using JobPortal.Data.Constants;
using JobPortal.Data.Entities;
using JobPortal.Data.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace JobPortal.Pages
{
    [Authorize(Roles = RoleNames.Candidate)]
    public class JobApplicationModel : PageModel
    {
        private const string SessionKey = "JobApplications";
        private const string RedirectUrlKey = "RedirectUrl";
        private readonly IRepository<Job> _jobRepository;
        private readonly IRepository<JobApplication> _jobAppRepository;

        [BindProperty]
        public JobApplication JobApplication { get; set; } = new JobApplication();

        public JobApplicationModel(IRepository<Job> portalRepository, IRepository<JobApplication> jobAppRepository)
        {
            _jobRepository = portalRepository;
            _jobAppRepository = jobAppRepository;
        }

        public IActionResult OnGet(int jobId, string? redirectUrl = null)
        {
            var job = _jobRepository.Query().FirstOrDefault(j => j.JobID == jobId);
            if (job == null)
                return Redirect(redirectUrl ?? "~/");

            var savedApplications = LoadFromSession();
            var existingApplication = savedApplications.FirstOrDefault(app => app.JobID == jobId);

            if (existingApplication != null)
                JobApplication = existingApplication;
            else
                JobApplication.JobID = jobId;

            JobApplication.Job = job;

            if (!string.IsNullOrEmpty(redirectUrl))
            {
                TempData[RedirectUrlKey] = redirectUrl;
            }

            return Page();
        }

        public IActionResult OnPost()
        {
            var savedApplications = LoadFromSession();

            if (!ModelState.IsValid)
            {
                JobApplication.Job = _jobRepository.Query().FirstOrDefault(j => j.JobID == JobApplication.JobID);
                SaveOrUpdateApplication(savedApplications, JobApplication);
                SaveToSession(savedApplications);
                return Page();
            }

            _jobAppRepository.Add(JobApplication);
            _jobAppRepository.SaveChages();

            savedApplications.RemoveAll(app => app.JobID == JobApplication.JobID);
            SaveToSession(savedApplications);

            if (TempData.TryGetValue(RedirectUrlKey, out var redirectUrlObj) && redirectUrlObj is string redirectUrl)
            {
                return Redirect(redirectUrl);
            }

            return Redirect("~/");
        }

        public IActionResult OnPostAutoSave()
        {
            var savedApplications = LoadFromSession();
            SaveOrUpdateApplication(savedApplications, JobApplication);
            SaveToSession(savedApplications);

            return new JsonResult(new { status = "success", savedAt = DateTime.UtcNow });
        }

        private List<JobApplication> LoadFromSession()
        {
            var json = HttpContext.Session.GetString(SessionKey);
            return string.IsNullOrEmpty(json)
                ? new List<JobApplication>()
                : JsonSerializer.Deserialize<List<JobApplication>>(json);
        }

        private void SaveToSession(List<JobApplication> applications)
        {
            var json = JsonSerializer.Serialize(applications);
            HttpContext.Session.SetString(SessionKey, json);
        }

        private void SaveOrUpdateApplication(List<JobApplication> applications, JobApplication updatedApp)
        {
            var existing = applications.FirstOrDefault(a => a.JobID == updatedApp.JobID);
            if (existing != null)
            {
                applications.Remove(existing);
            }
            applications.Add(updatedApp);
        }
    }
}
