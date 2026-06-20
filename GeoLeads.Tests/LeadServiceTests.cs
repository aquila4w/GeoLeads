using GeoLeads.API.Dtos;
using GeoLeads.API.Services;
using GeoLeads.Data.Context;
using GeoLeads.Data.Model;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace GeoLeads.Tests;

public class LeadServiceTests
{
    private static AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase("leads-" + Guid.NewGuid())
            .Options;
        var db = new AppDbContext(options);

        var statusNew = new LeadStatus { Status = "New" };
        var statusContacted = new LeadStatus { Status = "Contacted" };
        var owner = new OwnerType { Type = "Owner" };
        var income = new Income { IncomeRange = "< $50k" };
        var homeValue = new HomeValue { HomeValueRange = "< $250k" };
        var territory = new Territory { Name = "North" };

        db.LeadStatuses.AddRange(statusNew, statusContacted);
        db.OwnerTypes.Add(owner);
        db.Incomes.Add(income);
        db.HomeValues.Add(homeValue);
        db.Territories.Add(territory);

        db.Leads.Add(new Lead
        {
            Name = "Test Lead",
            Address = "1 Main St",
            HomeSize = 1500m,
            ResidentSince = 2018,
            BedroomCount = 3m,
            LeadStatus = statusNew,
            OwnerType = owner,
            Income = income,
            HomeValue = homeValue,
            Territory = territory,
            Latitude = 47.5m,
            Longitude = -117.5m,
            PhoneNumber = "555-0100",
        });

        db.SaveChanges();
        return db;
    }

    [Fact]
    public async Task GetSummariesAsync_ReturnsLead_WithStatusAndLocation()
    {
        var db = CreateContext();
        var service = new LeadService(db);

        var summaries = await service.GetSummariesAsync();

        var summary = Assert.Single(summaries);
        Assert.Equal("Test Lead", summary.Name);
        Assert.Equal("New", summary.LeadStatus);
        Assert.NotNull(summary.Location);
        Assert.Equal(47.5m, summary.Location!.Lat);
        Assert.Equal(-117.5m, summary.Location.Lng);
    }

    [Fact]
    public async Task GetDetailAsync_ReturnsResolvedLookupNames()
    {
        var db = CreateContext();
        var service = new LeadService(db);

        var detail = await service.GetDetailAsync(1);

        Assert.NotNull(detail);
        Assert.Equal("New", detail!.LeadStatus);
        Assert.Equal("Owner", detail.OwnerType);
        Assert.Equal("< $50k", detail.Income);
        Assert.Equal("< $250k", detail.HomeValue);
        Assert.Equal("North", detail.Territory);
    }

    [Fact]
    public async Task UpdateStatusAsync_PersistsNewStatus()
    {
        var db = CreateContext();
        var service = new LeadService(db);

        var result = await service.UpdateStatusAsync(1, 2);

        Assert.True(result);
        var lead = await db.Leads.AsNoTracking().SingleAsync(l => l.Id == 1);
        Assert.Equal(2, lead.LeadStatusId);
    }

    [Fact]
    public async Task UpdateStatusAsync_ReturnsFalseForMissingLead()
    {
        var db = CreateContext();
        var service = new LeadService(db);

        var result = await service.UpdateStatusAsync(999, 2);

        Assert.False(result);
    }
}
