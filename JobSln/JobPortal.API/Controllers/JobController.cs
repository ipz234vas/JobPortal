using JobPortal.API.Models;
using JobPortal.API.Models.DTOs;
using JobPortal.Data.Constants;
using JobPortal.Data.Entities;
using JobPortal.Data.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JobPortal.API.Controllers
{
    [ApiController]
    [Authorize]
    [AllowAnonymous] //temporary
    [Route("api/[controller]")]
    public class JobController : ControllerBase
    {
        private readonly IRepository<Job> _jobRepository;

        public JobController(IRepository<Job> jobRepository)
        {
            _jobRepository = jobRepository;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var jobs = _jobRepository.Query().ToList();
            return Ok(jobs);
        }

        [HttpGet("paged")]
        public IActionResult GetPaged([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 2, [FromQuery] string? category = null)
        {
            var query = _jobRepository.Query();

            if (!string.IsNullOrEmpty(category))
            {
                query = query.Where(j => j.Category == category);
            }

            var totalItems = query.Count();

            var jobs = query
                .OrderBy(j => j.JobID)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var pagingInfo = new PagingInfo
            {
                TotalItems = totalItems,
                ItemsPerPage = pageSize,
                CurrentPage = pageNumber
            };

            var result = new JobListingDto
            {
                Jobs = jobs,
                PagingInfo = pagingInfo,
                CurrentCategory = category
            };

            return Ok(result);
        }


        [HttpGet("{id}")]
        public IActionResult GetById(long id)
        {
            var job = _jobRepository.GetById(id);
            if (job == null) return NotFound();
            return Ok(job);
        }

        [HttpPost]
        [Authorize(Roles = RoleNames.Admin + "," + RoleNames.Employer)]
        public IActionResult Create([FromBody] Job job)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            job.PostedDate = DateTime.Now;
            _jobRepository.Add(job);
            _jobRepository.SaveChages();

            return CreatedAtAction(nameof(GetById), new { id = job.JobID }, job);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = RoleNames.Admin)]
        public IActionResult Update(long id, [FromBody] Job job)
        {
            job.JobID = id;

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _jobRepository.Update(job);
            _jobRepository.SaveChages();

            return NoContent();
        }

        [Authorize(Roles = RoleNames.Admin)]
        [HttpDelete("{id}")]
        public IActionResult Delete(long id)
        {
            var job = _jobRepository.GetById(id);
            if (job == null)
                return NotFound();

            _jobRepository.Delete(job);
            _jobRepository.SaveChages();

            return NoContent();
        }
    }
}
