using System.ComponentModel.DataAnnotations;

namespace GeoLeads.Data.Model
{
	public class LeadStatus
	{
		[Key]
		public int Id { get; set; }
		[Required]
		[MaxLength(50)]
		public string Status { get; set; } = null!;
	}
}