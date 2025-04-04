using JobPortal.Models;
using Microsoft.AspNetCore.Mvc;

namespace JobPortal.Components
{
    public class NavigationMenuViewComponent : ViewComponent
    {
        private IPortalRepository _portalRepository;

        public NavigationMenuViewComponent(IPortalRepository portalRepository)
        {
            _portalRepository = portalRepository;
        }

        public IViewComponentResult Invoke()
        {
            ViewBag.SelectedCategory = HttpContext.Request.Query["category"].ToString();

            return View(_portalRepository.Jobs
            .Select(x => x.Category)
            .Distinct()
            .OrderBy(x => x));
        }
    }
}
