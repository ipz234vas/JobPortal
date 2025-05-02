using JobPortal.Data.Entities;
using JobPortal.Data.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace JobPortal.Components
{
    public class NavigationMenuViewComponent : ViewComponent
    {
        private IRepository<Job> _jobRepository;

        public NavigationMenuViewComponent(IRepository<Job> jobRepository)
        {
            _jobRepository = jobRepository;
        }

        public IViewComponentResult Invoke()
        {
            ViewBag.SelectedCategory = HttpContext.Request.Query["category"].ToString();

            return View(_jobRepository.Query()
            .Select(x => x.Category)
            .Distinct()
            .OrderBy(x => x));
        }
    }
}
