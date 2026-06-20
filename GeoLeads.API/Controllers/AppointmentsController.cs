using GeoLeads.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace GeoLeads.API.Controllers;

[ApiController]
[Route("api/appointments")]
public class AppointmentsController(IAppointmentService appointmentService) : ControllerBase
{
    [HttpGet("available-slots")]
    public async Task<List<DateTime>> GetAvailableSlots(
        [FromQuery] string dateMin,
        [FromQuery] string dateMax,
        [FromQuery] string timeMin,
        [FromQuery] string timeMax,
        CancellationToken ct)
        => await appointmentService.GetAvailableSlotsAsync(dateMin, dateMax, timeMin, timeMax, ct);
}
