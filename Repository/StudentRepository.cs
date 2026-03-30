using WebApplication2.Data;
using WebApplication2.Migrations;
using WebApplication2.Models;

namespace WebApplication2.Repository
{
	public class StudentRepository
	{


		private readonly AppDbContext _context;

		public StudentRepository(AppDbContext context) { _context = context; }

		public Student FindByID(int id)
		{
			return _context.Students.FirstOrDefault(e => e.UserId == id);
		}

		public bool Save(Student student)
		{
			try
			{
				_context.Students.Add(student);
				_context.SaveChanges();
				return true;
			}
			catch (Exception e)
			{
				// Log the error so you aren't flying blind!
				Console.WriteLine(e.InnerException?.Message ?? e.Message);
				return false;
			}
		}


		public bool Update(Student student)
		{
			try
			{
				_context.Students.Update(student);
				_context.SaveChanges();
				return true;
			}
			catch (Exception e)
			{
				Console.WriteLine(e.InnerException?.Message ?? e.Message);
				return false;
			}
		}
		 

	}
}
