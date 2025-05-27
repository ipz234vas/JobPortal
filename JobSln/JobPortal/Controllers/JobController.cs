using JobPortal.Data.Constants;
using JobPortal.Data.Entities;
using JobPortal.Data.Repositories;
using JobPortal.Hubs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace JobPortal.Controllers
{
    [Authorize]
    public class JobController : Controller
    {
        private readonly IRepository<Job> _jobRepository;
        private readonly IHubContext<JobHub, IJobClient> _hubContext;

        public JobController(IRepository<Job> jobRepository, IHubContext<JobHub, IJobClient> hubContext)
        {
            _jobRepository = jobRepository;
            _hubContext = hubContext;
        }

        [Authorize(Roles = RoleNames.Admin)]
        public IActionResult Index()
        {
            var jobs = _jobRepository.Query().ToList();
            return View(jobs);
        }

        public IActionResult Details(long id)
        {
            var job = _jobRepository
                .Query()
                .Where(j => j.JobID == id)
                .Include(j => j.JobApplications)
                .FirstOrDefault();

            if (job == null)
                return NotFound();

            return View(job);
        }

        [Authorize(Roles = RoleNames.Admin + "," + RoleNames.Employer)]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [Authorize(Roles = RoleNames.Admin + "," + RoleNames.Employer)]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Job job)
        {
            if (!ModelState.IsValid)
                return View(job);

            job.PostedDate = DateTime.Now;
            _jobRepository.Add(job);
            _jobRepository.SaveChages();
            _hubContext.Clients.Group(job.Category).ReceiveNewJob(job);

            return RedirectToAction(nameof(Details), new { id = job.JobID });
        }
        [Authorize(Roles = RoleNames.Admin)]
        public IActionResult Edit(long id)
        {
            var job = _jobRepository.GetById(id);
            if (job == null)
                return NotFound();

            return View(job);
        }

        [HttpPost]
        [Authorize(Roles = RoleNames.Admin)]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(long id, Job job)
        {
            if (id != job.JobID)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(job);

            _jobRepository.Update(job);
            _jobRepository.SaveChages();

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [Authorize(Roles = RoleNames.Admin)]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(long id)
        {
            var job = _jobRepository.GetById(id);
            if (job == null)
                return NotFound();

            _jobRepository.Delete(job);
            _jobRepository.SaveChages();

            return RedirectToAction(nameof(Index));
        }
    }
}
