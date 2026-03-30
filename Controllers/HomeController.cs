using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using WebApplication2.Dto;
using WebApplication2.Migrations;
using WebApplication2.Models;
using WebApplication2.Repository;

namespace WebApplication2.Controllers
{
	public class HomeController : Controller
	{


		private readonly UserRepository Urepo;
		private readonly StudentRepository Srepo;
		private readonly FacultyRepo Frepo;
		public HomeController(UserRepository urepo,StudentRepository srepo, FacultyRepo frepo) {
			Urepo = urepo;
			Srepo = srepo;
			Frepo = frepo;
		}


		//Index
		public IActionResult Index()
		{
			return View();
		}

		public IActionResult Privacy()
		{
			return View();
		}


		//Login 
		public IActionResult Login()
		{
			return View();
		}


		[HttpPost]
		public IActionResult Login(string email, string password)
		{

			if(!ModelState.IsValid) {
				return View();
			}
			if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
			{
				ModelState.AddModelError("", "Email and Password are required.");
			
				ViewBag.EnteredEmail = "";
				return View();
			}

			User user = Urepo.FindByEmail(email);
			Student stu = Srepo.FindByID(user.UserId);

			if (user == null)
			{
				ModelState.Clear();
				ViewBag.EnteredEmail = ""; 
				ModelState.AddModelError("", "Email not found. Please register first.");
				return View();
			}

			if (user.Password != password)
			{
				ModelState.Clear();
				ViewBag.EnteredEmail = ""; 
				ModelState.AddModelError("", "Incorrect password. Please try again.");
				return View();
			}

		
			HttpContext.Session.SetString("UserEmail", email);
			HttpContext.Session.SetString("Role", user.Role);
			HttpContext.Session.SetInt32("UserId", user.UserId);
			HttpContext.Session.SetInt32("Id", stu.StudentId);
			var status = user.student?.ApprovalStatus ?? "Pending";
			HttpContext.Session.SetString("Status", status);
		
			return RedirectToAction("Index", "Home");
		}

		//Register
		public IActionResult Register()
		{
			return View();
		}


		[HttpPost]
		public IActionResult Register(User users)
		{

			if (!ModelState.IsValid)
			{
				return View(users);
			}
	
			if (Urepo.FindByEmail(users.Email) != null)
			{
				ModelState.AddModelError("", "Email already registered.");
				return View();
			}

		
			var user = new User()
			{
				Email = users.Email,
		
				Password = users.Password,
				ConfirmPassword = users.ConfirmPassword,
				Role = "STUDENT"
			};

			if (Urepo.Save(user))
			{
				

				HttpContext.Session.SetString("UserEmail", user.Email);
				HttpContext.Session.SetString("Role", user.Role);
				return RedirectToAction("Details", "Home");
			}

			ModelState.AddModelError("", "System error, please try again.");
			return View();
		}


	    //Get Student Details
		public IActionResult Details()
		{
			
			return View();
		}




		[HttpPost]
		public IActionResult Details(Student student)
		{
			var email = HttpContext.Session.GetString("UserEmail");
			if (string.IsNullOrEmpty(email))
				return RedirectToAction("Login", "Home");

			if (!ModelState.IsValid)
				return View(student);

			User user = Urepo.FindByEmail(email);
			if (user == null)
			{
				ModelState.AddModelError("", "User not found.");
				return View(student);
			}

			user.student ??= new Student();

			user.student.Name = student.Name;
			user.student.Department = student.Department;
			user.student.ContactNumber = student.ContactNumber;
			user.student.EnrollmentYear = student.EnrollmentYear;
			user.student.UserId =  user.UserId;
			Console.WriteLine(user.student.UserId);

			HttpContext.Session.SetString("Status",
				user.student.ApprovalStatus);

			if (Urepo.Update(user))
				return RedirectToAction("Index", "Home");

			ModelState.AddModelError("", "Unable to save student information.");
			return View(student);
		}

		//Student Profile
		public IActionResult Profile()
		{
			string email = HttpContext.Session.GetString("UserEmail");
			if (string.IsNullOrEmpty(email))
			{
				return RedirectToAction("Login", "Home");
			}

			
			var user = Urepo.FindByEmail(email);
			if (user == null) return NotFound("User account not found.");

	
			var student = Srepo.FindByID(user.UserId);

			if (student == null)
			{
				return RedirectToAction("Details", "Home");
			}
			ProfileDtocs pd = new ProfileDtocs()
			{
				Name = student.Name ?? "No Name Provided",
				Email = user.Email,
				Department = student.Department ?? "Not Assigned",
				ContactNumber = student.ContactNumber ?? "N/A",
				EnrollmentYear = student.EnrollmentYear,
				ApprovalStatus = student.ApprovalStatus ?? "Pending"
			};

			return View(pd);
		}



		//Faculty Details
		public IActionResult FacultyDetails() {
			 return View();	
		}


		// --- CHANGE 1: This should be a GET request (Remove [HttpPost]) ---
		public IActionResult FacultyProfile()
		{
			string email = HttpContext.Session.GetString("UserEmail");
			if (string.IsNullOrEmpty(email)) return RedirectToAction("Login", "Home");

			var user = Urepo.FindByEmail(email);
			if (user == null) return NotFound("User account not found.");

			var faculty = Frepo.FindByID(user.UserId);
			if (faculty == null) return RedirectToAction("FacultyDetails", "Home");

			ProfileDtocs pd = new ProfileDtocs()
			{
				Name = faculty.Name ?? "No Name Provided",
				Email = user.Email,
				Role = user.Role ?? "Faculty",
				Department = faculty.Department ?? "Not Assigned",
				ContactNumber = faculty.ContactNumber ?? "N/A",
				EnrollmentYear = null,
				ApprovalStatus = "Verified"
			};

			return View(pd);
		}

		// --- CHANGE 2: Add the POST logic for saving Faculty Details ---
		[HttpPost]
		public IActionResult FacultyDetails(Faculty faculty)
		{
			var email = HttpContext.Session.GetString("UserEmail");
			if (string.IsNullOrEmpty(email)) return RedirectToAction("Login", "Home");

			if (!ModelState.IsValid) return View(faculty);

			User user = Urepo.FindByEmail(email);
			if (user == null) return View(faculty);

			// Initialize faculty if null
			user.faculty ??= new Faculty();
			user.faculty.Name = faculty.Name;
			user.faculty.Department = faculty.Department;
			user.faculty.ContactNumber = faculty.ContactNumber;
			user.faculty.UserId = user.UserId;

			if (Urepo.Update(user))
			{
				return RedirectToAction("FacultyProfile", "Home"); // Go to profile after saving
			}

			ModelState.AddModelError("", "Unable to save faculty information.");
			return View(faculty);
		}



		//Logout
		public IActionResult Logout()
		{
			HttpContext.Session.Remove("UserEmail");

			
			HttpContext.Session.Clear();

			return RedirectToAction("Index", "Home");
		}

		[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
		public IActionResult Error()
		{
			return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
		}
	}
}
