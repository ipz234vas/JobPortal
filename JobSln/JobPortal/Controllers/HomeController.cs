using JobPortal.Models;
using JobPortal.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace JobPortal.Controllers
{
    public class HomeController : Controller
    {
        private IPortalRepository _repository;
        public HomeController(IPortalRepository repository)
        {
            _repository = repository;
        }
        public IActionResult Index(int pageNumber = 1, int pageSize = 3)
        {
            var totalItems = _repository.Jobs.Count();

            var jobs = _repository.Jobs
                .OrderBy(job => job.JobID)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var pagingInfo = new PagingInfo
            {
                TotalItems = totalItems,
                ItemsPerPage = pageSize,
                CurrentPage = pageNumber
            };

            var viewModel = new JobListingViewModel
            {
                Jobs = jobs,
                PagingInfo = pagingInfo
            };

            return View(viewModel);
        }
    }
}
