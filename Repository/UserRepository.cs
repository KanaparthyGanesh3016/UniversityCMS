using Microsoft.EntityFrameworkCore;
using WebApplication2.Data;
using WebApplication2.Models;

namespace WebApplication2.Repository
{
	public class UserRepository
	{
		private readonly AppDbContext _context;

		public UserRepository(AppDbContext context) { _context = context; }

		public User FindByEmail(string email)
		{
			return _context.Users
	.Include(u => u.student)
	.FirstOrDefault(u => u.Email == email);
		}

		public bool Save(User user)
		{
			try
			{
				_context.Users.Add(user);
				_context.SaveChanges();
				return true;
			}
			catch (Exception e)
			{
				
				Console.WriteLine(e.InnerException?.Message ?? e.Message);
				return false;
			}
		}


		public bool Update(User user)
		{
			try
			{
				_context.Users.Update(user);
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
