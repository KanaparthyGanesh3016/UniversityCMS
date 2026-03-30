using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebApplication2.Data;
using WebApplication2.Models;
using Microsoft.EntityFrameworkCore;

namespace WebApplication2.Controllers
{
	public class StudentController : Controller
	{
		private readonly AppDbContext _context;
		public StudentController(AppDbContext context)
		{
			_context = context; 
		}

		public async Task<IActionResult> Index()
		{
		
			var students = await _context.Students
				.OrderByDescending(s => s.StudentId)
				.ToListAsync();

			return View(students);
		}

		public async Task<IActionResult> IndexFilter(string filter)
		{
			if (string.IsNullOrWhiteSpace(filter))
			{
				return RedirectToAction(nameof(Index));
			}
			var filteredStudents = await _context.Students
				.Where(s => s.ApprovalStatus == filter)
				.OrderByDescending(s => s.StudentId)
				.ToListAsync();

			
			return View("Index", filteredStudents);
		}
		
		public IActionResult Create()
		{
			return View(); 
		}
		[HttpPost] 
		public IActionResult Create(Student student)
		{

			if (ModelState.IsValid)
			{

				_context.Students.Add(student);
				_context.SaveChanges();
				return RedirectToAction("Index");
			}
			return View(student);

		}

		public IActionResult Details(int id)
		{
			var student = _context.Students.Find(id);
			return View(student);
		}

		[HttpPost]
		public IActionResult Details(Student student)
		{
			if(ModelState.IsValid)
			{
				_context.Students.Update(student);
				_context.SaveChanges();
				return RedirectToAction("Index");
			}
			return View(student);
		}

	
	

		public IActionResult Delete(int id)
		{
			
				var student = _context.Students.Find(id);
			if(student == null)
			{
				return NotFound();
			}
			_context.Students.Remove(student);
			_context.SaveChanges();
			return RedirectToAction("Index");

 		}
		 



public IActionResult PendingApprovals()
{
    if (HttpContext.Session.GetString("Role") != "REGISTER") return Unauthorized();

    var pendingStudents = _context.Students
        .Where(s => s.ApprovalStatus == "PENDING")
        .ToList();
    return View(pendingStudents);
}

[HttpPost]
public IActionResult Approve(int id)
{
    var student = _context.Students.Find(id);
    if (student != null)
    {
        student.ApprovalStatus = "APPROVED";
        _context.SaveChanges();
    }
    return RedirectToAction("PendingApprovals");
}
	}
}
