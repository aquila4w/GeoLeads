using System.Globalization;
using GeoLeads.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace GeoLeads.API.Services;

public class AppointmentService(AppDbContext db) : IAppointmentService
{
    private const int SlotIntervalHours = 1;

    public async Task<List<DateTime>> GetAvailableSlotsAsync(
        string dateMin, string dateMax, string timeMin, string timeMax,
        CancellationToken ct = default)
    {
        var startDate = DateTime.ParseExact(dateMin, "M/d/yyyy", CultureInfo.InvariantCulture);
        var endDate = DateTime.ParseExact(dateMax, "M/d/yyyy", CultureInfo.InvariantCulture);
        var startTime = DateTime.ParseExact(timeMin, "h:mm tt", CultureInfo.InvariantCulture);
        var endTime = DateTime.ParseExact(timeMax, "h:mm tt", CultureInfo.InvariantCulture);

        var slots = new List<DateTime>();
        for (var date = startDate; date.Date <= endDate.Date; date = date.AddDays(1))
        {
            for (var slot = new DateTime(date.Year, date.Month, date.Day, startTime.Hour, startTime.Minute, 0);
                 slot < new DateTime(date.Year, date.Month, date.Day, endTime.Hour, endTime.Minute, 0);
                 slot = slot.AddHours(SlotIntervalHours))
            {
                slots.Add(slot);
            }
        }

        // Booked = active appointments (not completed or cancelled).
        var booked = await db.Appointments.AsNoTracking()
            .Where(a => a.AppointmentStatus != null
                && a.AppointmentStatus.Status != "Completed"
                && a.AppointmentStatus.Status != "Cancelled")
            .Select(a => a.StartDateTime)
            .ToListAsync(ct);

        slots.RemoveAll(booked.Contains);
        return slots;
    }
}
