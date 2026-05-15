using Microsoft.AspNetCore.Mvc;
using System.Diagnostics.CodeAnalysis;

namespace NewEvent.Areas.admin.Controllers
{
    [Area("admin")]

    public class HomeController : Controller
	{
		public readonly DAL.AppDBContext _context;
		public HomeController(DAL.AppDBContext context)
		{
            _context = context;
        }
        public IActionResult Index()
		{
			return View();
		}
	}
}
