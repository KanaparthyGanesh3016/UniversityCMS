using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.Metrics;

namespace WebApplication2.Models
{
	public class AcademicRecord
	{
		[Key]
		public int RecordId { get; set; }

		[ForeignKey("Student")]
		public int StudentId { get; set; }

		[ForeignKey("Course")]
		public int CourseId { get; set; }

		public string Grade { get; set; }

		public string Semester { get; set; }

		public Student Student { get; set; }
		public Course Course { get; set; }
	}
}
