using System.ComponentModel.DataAnnotations;

namespace GeoLeads.Data.Model
{
	public class OwnerType
	{
		[Key]
		public int Id { get; set; }
		[Required]
		[MaxLength(50)]
		public string Type { get; set; } = null!;
	}
}