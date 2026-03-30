using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Dto
{
	public class ProfileDtocs
	{
		public string? Name { get; set; }

		public string Email { get; set; }
		public string? Department { get; set; }

		public string? Role { get; set; } 


		public string? ContactNumber { get; set; }

		public int? EnrollmentYear { get; set; }

		public string ApprovalStatus { get; set; } 
	}
}
