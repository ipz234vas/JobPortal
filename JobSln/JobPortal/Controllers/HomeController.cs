using JobPortal.Data.Entities;
using JobPortal.Data.Repositories;
using JobPortal.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JobPortal.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private IRepository<Job> _jobRepository;
        public HomeController(IRepository<Job> jopRepository)
        {
            _jobRepository = jopRepository;
        }
        public IActionResult Index(int pageNumber = 1, int pageSize = 2, string? category = null)
        {
            var totalItems = category == null ? _jobRepository.Query().Count() : _jobRepository.Query().Where(j => j.Category == category).Count();

            var jobs = _jobRepository.Query()
                .Where(p => category == null || p.Category == category)
                .OrderBy(job => job.JobID)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var pagingInfo = new PagingInfo
            {
                TotalItems = totalItems,
                ItemsPerPage = pageSize,
                CurrentPage = pageNumber,
            };

            var viewModel = new JobListingViewModel
            {
                Jobs = jobs,
                PagingInfo = pagingInfo,
                CurrentCategory = category
            };

            return View(viewModel);
        }
    }
}
