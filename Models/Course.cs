using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Models
{
	public class Course
	{
		[Key]
		public int CourseID { get; set; }

		[StringLength(50)]
		public string CourseName { get; set; }
		public int Credits { get; set; }
		public string Department {  get; set; }

		public string SemesterOffered { get; set; }


		public ICollection<Enrollment>? enrollments { get; set; }
	}
}
