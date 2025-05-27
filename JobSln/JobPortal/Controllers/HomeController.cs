using JobPortal.Data.Entities;
using JobPortal.Data.Repositories;
using JobPortal.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace JobPortal.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private IRepository<Job> _jobRepository;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public HomeController(IRepository<Job> jobRepository,
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager)
        {
            _jobRepository = jobRepository;
            _userManager = userManager;
            _signInManager = signInManager;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubscribeToCategory(string category, string? returnUrl = null)
        {
            if (string.IsNullOrWhiteSpace(category))
                return BadRequest("Category is required");

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            user.Category = category;
            await _userManager.UpdateAsync(user);
            await _signInManager.RefreshSignInAsync(user);

            return returnUrl != null ? Redirect(returnUrl) : RedirectToAction("Index");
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
