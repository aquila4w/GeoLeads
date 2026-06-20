using System.ComponentModel.DataAnnotations;

namespace GeoLeads.Data.Model
{
	public class Territory
	{
		[Key]
		public int Id { get; set; }
		[Required]
		[MaxLength(50)]
		public string Name { get; set; } = null!;
	}
}