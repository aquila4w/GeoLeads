namespace GeoLeads.API.Services;

public interface IAppointmentService
{
    Task<List<DateTime>> GetAvailableSlotsAsync(
        string dateMin, string dateMax, string timeMin, string timeMax,
        CancellationToken ct = default);
}
