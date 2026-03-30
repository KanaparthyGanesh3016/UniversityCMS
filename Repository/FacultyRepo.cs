using WebApplication2.Data;
using WebApplication2.Models;

namespace WebApplication2.Repository
{
	public class FacultyRepo
	{
		private readonly AppDbContext _context;

		public FacultyRepo(AppDbContext context) { _context = context; }


		public Faculty FindByID(int id)
		{
			return _context.Faculty.FirstOrDefault(e => e.UserId == id);
		}

	}
}
