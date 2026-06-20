using System.ComponentModel.DataAnnotations;

namespace GeoLeads.API.Dtos;

public record LeadSummaryDto(int Id, string? Name, string? LeadStatus, LocationDto? Location);

public record LeadDetailDto
{
    public int Id { get; init; }
    public string? Name { get; init; }
    public string? Address { get; init; }
    public decimal? HomeSize { get; init; }
    public int? ResidentSince { get; init; }
    public decimal? BedroomCount { get; init; }
    public int? OwnerTypeId { get; init; }
    public string? OwnerType { get; init; }
    public int? IncomeId { get; init; }
    public string? Income { get; init; }
    public int? HomeValueId { get; init; }
    public string? HomeValue { get; init; }
    public int? TerritoryId { get; init; }
    public string? Territory { get; init; }
    public int? LeadStatusId { get; init; }
    public string? LeadStatus { get; init; }
    public LocationDto? Location { get; init; }
    public string? PhoneNumber { get; init; }
}

public record UpdateLeadStatusRequest
{
    [Range(1, int.MaxValue)]
    public int LeadStatusId { get; init; }
}
