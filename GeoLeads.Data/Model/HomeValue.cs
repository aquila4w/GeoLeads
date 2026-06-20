using System.ComponentModel.DataAnnotations;

namespace GeoLeads.Data.Model
{
	public class HomeValue
	{
		[Key]
		public int Id { get; set; }
		[Required]
		[MaxLength(50)]
		public string HomeValueRange { get; set; } = null!;
	}
}