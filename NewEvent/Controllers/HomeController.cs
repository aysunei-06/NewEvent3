using Microsoft.AspNetCore.Mvc;
using NewEvent.DAL;
using NewEvent.Models;


namespace NewEvent.Controllers
{
    public class HomeController : Controller
    {
		public readonly DAL.AppDBContext _context;

		public HomeController(AppDBContext context)
		{
			_context = context;
		}
		public IActionResult Index()
        {
			List<Speakers> speaker = new List<Speakers> {
				new Speakers {  Designation = "CEO", FullName = "John Doe", ImageUrl = "speakers-img1.jpg" },
				new Speakers {  Designation = "CTO", FullName = "Jane Doe",  ImageUrl = "speakers-img2.jpg" },
				new Speakers {  Designation = "CFO", FullName = "Jack Doe",  ImageUrl = "speakers-img3.jpg" },
				new Speakers { Designation = "COO", FullName = "Jill Doe",  ImageUrl = "speakers-img4.jpg" },
				new Speakers { Designation = "CMO", FullName = "Jim Doe",  ImageUrl = "speakers-img5.jpg" }

			};


			//_context.AddRange(speaker);
			//_context.SaveChanges();
			return View(speaker);
		}
    }
}
