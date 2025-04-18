using JobPortal.Models;
using JobPortal.Models.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace JobPortal.Controllers
{
    public class JobController : Controller
    {
        private readonly IRepository<Job> _jobRepository;

        public JobController(IRepository<Job> jobRepository)
        {
            _jobRepository = jobRepository;
        }

        public IActionResult Index()
        {
            var jobs = _jobRepository.Query().ToList();
            return View(jobs);
        }

        public IActionResult Details(long id)
        {
            var job = _jobRepository.GetById(id);
            if (job == null)
                return NotFound();

            return View(job);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Job job)
        {
            if (!ModelState.IsValid)
                return View(job);

            job.PostedDate = DateTime.Now;
            _jobRepository.Add(job);
            _jobRepository.SaveChages();
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(long id)
        {
            var job = _jobRepository.GetById(id);
            if (job == null)
                return NotFound();

            return View(job);
        }

        [HttpPost]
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

        public IActionResult Delete(long id)
        {
            var job = _jobRepository.GetById(id);
            if (job == null)
                return NotFound();

            return View(job);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(long id)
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
