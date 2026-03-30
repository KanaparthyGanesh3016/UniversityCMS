using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication2.Models
{
	public class Grade
	{
		[Key]
		public int GradeId { get; set; }

		[ForeignKey("Student")]
		public int StudentID { get; set; }

		[ForeignKey("Course")]
		public int CourseId { get; set; }
		public string GradeValue { get; set; }

		public string Remarks { get; set; }

		public Student student { get; set; }
		public Course course { get; set; }

	}
}
