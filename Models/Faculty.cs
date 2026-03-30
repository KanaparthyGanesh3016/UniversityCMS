using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication2.Models
{
	public class Faculty
	{

		[Key]
		public int FacultyId { get; set; }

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

		public User? user { get; set; }

	}
}
