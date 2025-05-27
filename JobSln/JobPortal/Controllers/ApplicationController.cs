using JobPortal.Data.Constants;
using JobPortal.Data.Entities;
using JobPortal.Data.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JobPortal.Controllers
{
    [Authorize(Roles = RoleNames.Admin)]
    public class ApplicationController : Controller
    {
        private readonly IRepository<JobApplication> _jobApplicationRepository;
        private readonly IRepository<Job> _jobRepository;

        public ApplicationController(IRepository<JobApplication> jobApplicationRepository, IRepository<Job> jobRepository)
        {
            _jobApplicationRepository = jobApplicationRepository;
            _jobRepository = jobRepository;
        }

        public IActionResult Index()
        {
            var applications = _jobApplicationRepository.Query().Include(j => j.Job).ToList();
            return View(applications);
        }

        public IActionResult Details(long id)
        {
            var application = _jobApplicationRepository
                .Query()
                .Where(j => j.JobApplicationID == id)
                .Include(j => j.Job)
                .FirstOrDefault();
            if (application == null)
                return NotFound();

            return View(application);
        }

        public IActionResult Edit(long id)
        {
            var application = _jobApplicationRepository
                .Query()
                .Where(j => j.JobApplicationID == id)
                .Include(j => j.Job)
                .FirstOrDefault(); ;
            if (application == null)
                return NotFound();

            return View(application);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(long id, JobApplication application)
        {
            if (id != application.JobApplicationID)
                return BadRequest();

            if (!ModelState.IsValid)
            {
                application.Job = _jobRepository.GetById(application.JobID);
                return View(application);
            }

            _jobApplicationRepository.Update(application);
            _jobApplicationRepository.SaveChages();

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(long id)
        {
            var application = _jobApplicationRepository.GetById(id);
            if (application == null)
                return NotFound();

            _jobApplicationRepository.Delete(application);
            _jobApplicationRepository.SaveChages();

            return RedirectToAction(nameof(Index));
        }
    }
}
