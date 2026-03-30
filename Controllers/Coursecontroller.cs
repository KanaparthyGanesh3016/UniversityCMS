using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Data;
using WebApplication2.Models;

namespace WebApplication2.Controllers
{
	public class CourseController : Controller
	{
		private readonly AppDbContext _context;

		public CourseController (AppDbContext context)
		{
			_context = context;
		}

		public IActionResult Index()
		{
			var course = _context.Courses
		.Include(c => c.enrollments)
		
		.ToList();
			return View(course);
		}

		public IActionResult Create()
		{
			return View();
		}

		[HttpPost]
		public IActionResult Create(Course course)
		{
			if(ModelState.IsValid)
			{
				_context.Add(course);
				_context.SaveChanges();
				return RedirectToAction("Index");

			}
			return View(course);
		}

		
		public IActionResult Enroll(int id)
		{
			// 1. Get Student ID from Session safely
			int? userId = HttpContext.Session.GetInt32("UserId");
			if (userId == null) return RedirectToAction("Login", "Account");

			// 2. Fetch the Student and Course
			var student = _context.Students.FirstOrDefault(s => s.UserId == userId);
			var courseExists = _context.Courses.Any(c => c.CourseID == id);

			if (student == null || !courseExists) return NotFound();

			// 3. Prevent Duplicate Enrollments
			bool alreadyEnrolled = _context.Enrollments
				.Any(e => e.StudentId == student.StudentId && e.CourseId == id);

			if (!alreadyEnrolled)
			{
				Enrollment enroll = new Enrollment()
				{
					StudentId = student.StudentId,
					CourseId = id,
					EnrollmentStatus = "ENROLLED"
				};

				_context.Enrollments.Add(enroll);



				_context.SaveChanges();

				// This is the key: set the ID so the View knows WHICH card to change
				TempData["EnrolledCourseId"] = id;
				TempData["Success"] = "Successfully enrolled!";
			}
			else
			{
				TempData["Error"] = "You are already enrolled in this course.";
			}

			return RedirectToAction("Index");
		}

	}
}
