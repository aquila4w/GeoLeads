using System.ComponentModel.DataAnnotations;

namespace GeoLeads.Data.Model
{
	public class Income
	{
		[Key]
		public int Id { get; set; }
		[Required]
		[MaxLength(50)]
		public string IncomeRange { get; set; } = null!;
	}
}