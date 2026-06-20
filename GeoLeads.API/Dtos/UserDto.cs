namespace GeoLeads.API.Dtos;

public record UserDto(int Id, string Email, string FirstName, string LastName, string? PhoneNumber, int? UserTypeId);
