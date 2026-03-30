using Microsoft.AspNetCore.Mvc;
using WebApplication2.Data;
using WebApplication2.Models;

namespace WebApplication2.Controllers
{
	public class GradeController : Controller
	{
		private readonly AppDbContext _context;
		[HttpGet]
		public IActionResult Submit()
		{
			// This simply loads the empty page at /Grade/Submit
			return View();
		}

		[HttpPost]
		[ValidateAntiForgeryToken] // Protects against CSRF attacks
		public IActionResult Submit(Grade grade)
		{
			if (ModelState.IsValid)
			{
				_context.Grades.Add(grade);
				_context.SaveChanges();
				// Ensure you have an Index action or this will 404!
				return RedirectToAction("Index");
			}

			// If validation fails, return the user to the form with their data intact
			return View(grade);
			return RedirectToAction("Index");
		}
		
	}

}
