using System.ComponentModel.DataAnnotations;

namespace GeoLeads.Data.Model
{
	public class User
	{
		[Key]
		public int Id { get; set; }
		[Required]
		[MaxLength(50)]
		public string Email { get; set; } = null!;
		[Required]
		[MaxLength(50)]
		public string Password { get; set; } = null!;
		[Required]
		[MaxLength(50)]
		public string FirstName { get; set; } = null!;
		[Required]
		[MaxLength(50)]
		public string LastName { get; set; } = null!;
		public string? PhoneNumber { get; set; }
		public int? UserTypeId { get; set; }
	}
}