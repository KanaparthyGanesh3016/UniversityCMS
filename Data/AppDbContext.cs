using Microsoft.EntityFrameworkCore;
using WebApplication2.Models;
namespace WebApplication2.Data
{
	public class AppDbContext : DbContext
	{
		public AppDbContext(DbContextOptions <AppDbContext> Options ) : base(Options) { }
		

		public DbSet<User> Users { get; set; }

		public DbSet<Faculty> Faculty {  get; set; }

		//public DbSet<Register> Register { get; set; }

		public DbSet<Student> Students { get; set; }
		public DbSet <Course> Courses { get; set; }

		public DbSet<Enrollment> Enrollments { get; set; }

		public DbSet<Grade> Grades { get; set; }

		public DbSet<AcademicRecord> AcadenicRecords { get; set; }


	}
}
