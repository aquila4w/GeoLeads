using GeoLeads.API.Services;
using GeoLeads.Data.Context;
using GeoLeads.Data.Model;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace GeoLeads.Tests;

public class AppointmentServiceTests
{
    private static AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase("appts-" + Guid.NewGuid())
            .Options;
        var db = new AppDbContext(options);

        var scheduled = new AppointmentStatus { Status = "Scheduled" };
        var completed = new AppointmentStatus { Status = "Completed" };
        var cancelled = new AppointmentStatus { Status = "Cancelled" };
        db.AppointmentStatuses.AddRange(scheduled, completed, cancelled);

        var day = new DateTime(2026, 6, 20);

        // 9:00 AM has a Completed appointment -> completed is not "active", so the
        // slot must stay available.
        db.Appointments.Add(new Appointment
        {
            StartDateTime = day.AddHours(9),
            AppointmentStatus = completed,
        });
        // 10:00 AM has a Scheduled (active) appointment -> the slot must be excluded.
        db.Appointments.Add(new Appointment
        {
            StartDateTime = day.AddHours(10),
            AppointmentStatus = scheduled,
        });
        // 11:00 AM has a Cancelled appointment -> cancelled is not "active", so the
        // slot must stay available.
        db.Appointments.Add(new Appointment
        {
            StartDateTime = day.AddHours(11),
            AppointmentStatus = cancelled,
        });

        db.SaveChanges();
        return db;
    }

    [Fact]
    public async Task GetAvailableSlotsAsync_ExcludesActiveAppointmentsButKeepsCompletedAndCancelled()
    {
        var db = CreateContext();
        var service = new AppointmentService(db);

        // Window 9:00 AM - 12:00 PM on a single day -> generates 9:00, 10:00, 11:00.
        var slots = await service.GetAvailableSlotsAsync(
            "6/20/2026", "6/20/2026", "9:00 AM", "12:00 PM");

        var day = new DateTime(2026, 6, 20);
        Assert.Contains(day.AddHours(9), slots);    // Completed appointment -> kept
        Assert.DoesNotContain(day.AddHours(10), slots); // Scheduled (active) -> excluded
        Assert.Contains(day.AddHours(11), slots);   // Cancelled appointment -> kept
    }
}
