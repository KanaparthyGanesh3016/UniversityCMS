using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WebApplication2.Migrations;

namespace WebApplication2.Models
{
	public class User
	{

	     [Key]
		public int UserId { get; set; }

		[Required, StringLength(50)]
		[EmailAddress]
		public string Email { get; set; }


		[Required(ErrorMessage = "Password is required")]
		[StringLength(50, MinimumLength = 6, ErrorMessage = "Password must be between 6 and 50 characters")]
		[DataType(DataType.Password)]
		public string? Password { get; set; }

		[NotMapped]
		[DataType(DataType.Password)]
		[Display(Name = "Confirm Password")]
		[Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
		public string? ConfirmPassword { get; set; }

		public string? Role { get; set; }

		
		public Student? student { get; set;  }
		public Faculty? faculty { get; set; }

	}
}
