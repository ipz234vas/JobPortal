using JobPortal.Models;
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
		public IActionResult Index()
		{
			return View(_repository.Jobs);
		}
	}
}
