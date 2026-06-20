using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace GeoLeads.Data.Model
{
	public class Lead
	{
		[Key]
		public int Id { get; set; }
		[Required]
		[MaxLength(50)]
		public string? Name { get; set; }
		public string? Address { get; set; }
		[Precision(18, 2)]
		public decimal? HomeSize { get; set; }
		public int? ResidentSince { get; set; }
		[Precision(18, 1)]
		public decimal? BedroomCount { get; set; }
		public int? OwnerTypeId { get; set; }
		public OwnerType? OwnerType { get; set; }
		public int? IncomeId { get; set; }
		public Income? Income { get; set; }
		public int? HomeValueId { get; set; }
		public HomeValue? HomeValue { get; set; }
		[Precision(18, 15)]
		public decimal? Latitude { get; set; }
		[Precision(18, 15)]
		public decimal? Longitude { get; set; }
		public int? TerritoryId { get; set; }
		public Territory? Territory { get; set; }
		public int? LeadStatusId { get; set; }
		public LeadStatus? LeadStatus { get; set; }
		public string? PhoneNumber { get; set; }
	}
}