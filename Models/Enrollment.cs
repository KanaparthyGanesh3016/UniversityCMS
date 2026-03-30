using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication2.Models
{
	public class Enrollment
	{
		[Key]
		public int EnrollmentID { get; set; }
		
		public int StudentId { get; set; }

		
		public int CourseId { get; set; }
		public string EnrollmentStatus { get; set; }

		[ForeignKey("StudentId")]
		public Student Student { get; set; }

		[ForeignKey("CourseId")]
		public Course Course { get; set; }

	}
}
