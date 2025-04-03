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
		public IActionResult Index(int pageNumber = 1, int pageSize = 2, string? category = null)
		{
			var totalItems = category == null ? _repository.Jobs.Count() : _repository.Jobs.Where(j => j.Category == category).Count();

			var jobs = _repository.Jobs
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
