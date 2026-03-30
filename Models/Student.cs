using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication2.Models
{
	public class Student
	{
		[Key]
		public int StudentId { get; set; }

		[ForeignKey("User")]
		public int? UserId { get; set; }

		[Required(ErrorMessage = "Name is required")]
		[StringLength(50)]
		public string Name { get; set; }

		[Required(ErrorMessage = "Department is required")]
		[StringLength(50)]
		public string Department { get; set; }

		[Required(ErrorMessage = "Contact number is required")]
		[StringLength(50)]
		public string ContactNumber { get; set; }

		[Required(ErrorMessage = "Enrollment year is required")]
		public int EnrollmentYear { get; set; }

		public string ApprovalStatus { get; set; } = "PENDING";

		public ICollection<Enrollment>? Enrollments { get; set; }
		public ICollection<Grade>? Grades { get; set; }
	}
}