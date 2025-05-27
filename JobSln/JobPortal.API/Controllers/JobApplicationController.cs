using JobPortal.Data.Constants;
using JobPortal.Data.Entities;
using JobPortal.Data.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JobPortal.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class JobApplicationController : ControllerBase
    {
        private readonly IRepository<JobApplication> _jobApplicationRepository;
        private readonly IRepository<Job> _jobRepository;

        public JobApplicationController(IRepository<JobApplication> jobApplicationRepository, IRepository<Job> jobRepository)
        {
            _jobApplicationRepository = jobApplicationRepository;
            _jobRepository = jobRepository;
        }

        [HttpGet]
        [Authorize(Roles = RoleNames.Admin)]
        public IActionResult GetAll()
        {
            var applications = _jobApplicationRepository
                .Query()
                .Include(j => j.Job)
                .ToList();

            return Ok(applications);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = RoleNames.Admin)]
        public IActionResult Get(long id)
        {
            var application = _jobApplicationRepository
                .Query()
                .Include(j => j.Job)
                .FirstOrDefault(j => j.JobApplicationID == id);

            if (application == null)
                return NotFound();

            return Ok(application);
        }

        [HttpPost]
        [Authorize(Roles = RoleNames.Admin + "," + RoleNames.Candidate)]
        public IActionResult Create([FromBody] JobApplication application)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var job = _jobRepository.GetById(application.JobID);
            if (job == null)
                return BadRequest("Invalid JobID");

            application.Job = job;
            _jobApplicationRepository.Add(application);
            _jobApplicationRepository.SaveChages();

            return CreatedAtAction(nameof(Get), new { id = application.JobApplicationID }, application);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = RoleNames.Admin)]
        public IActionResult Update(long id, [FromBody] JobApplication application)
        {
            application.JobApplicationID = id;

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _jobApplicationRepository.Update(application);
            _jobApplicationRepository.SaveChages();

            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = RoleNames.Admin)]
        public IActionResult Delete(long id)
        {
            var application = _jobApplicationRepository.GetById(id);
            if (application == null)
                return NotFound();

            _jobApplicationRepository.Delete(application);
            _jobApplicationRepository.SaveChages();

            return NoContent();
        }
    }
}
