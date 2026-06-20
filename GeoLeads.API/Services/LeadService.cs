using GeoLeads.API.Dtos;
using GeoLeads.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace GeoLeads.API.Services;

public class LeadService(AppDbContext db) : ILeadService
{
    public async Task<List<LeadSummaryDto>> GetSummariesAsync(CancellationToken ct = default)
    {
        return await db.Leads.AsNoTracking()
            .Select(l => new LeadSummaryDto(
                l.Id,
                l.Name,
                l.LeadStatus != null ? l.LeadStatus.Status : null,
                l.Latitude.HasValue && l.Longitude.HasValue
                    ? new LocationDto(l.Latitude.Value, l.Longitude.Value)
                    : null))
            .ToListAsync(ct);
    }

    public async Task<LeadDetailDto?> GetDetailAsync(int id, CancellationToken ct = default)
    {
        return await db.Leads.AsNoTracking()
            .Where(l => l.Id == id)
            .Select(l => new LeadDetailDto
            {
                Id = l.Id,
                Name = l.Name,
                Address = l.Address,
                HomeSize = l.HomeSize,
                ResidentSince = l.ResidentSince,
                BedroomCount = l.BedroomCount,
                OwnerTypeId = l.OwnerTypeId,
                OwnerType = l.OwnerType != null ? l.OwnerType.Type : null,
                IncomeId = l.IncomeId,
                Income = l.Income != null ? l.Income.IncomeRange : null,
                HomeValueId = l.HomeValueId,
                HomeValue = l.HomeValue != null ? l.HomeValue.HomeValueRange : null,
                TerritoryId = l.TerritoryId,
                Territory = l.Territory != null ? l.Territory.Name : null,
                LeadStatusId = l.LeadStatusId,
                LeadStatus = l.LeadStatus != null ? l.LeadStatus.Status : null,
                Location = l.Latitude.HasValue && l.Longitude.HasValue
                    ? new LocationDto(l.Latitude.Value, l.Longitude.Value)
                    : null,
                PhoneNumber = l.PhoneNumber
            })
            .FirstOrDefaultAsync(ct);
    }

    public async Task<bool> UpdateStatusAsync(int id, int leadStatusId, CancellationToken ct = default)
    {
        var lead = await db.Leads.FindAsync(new object[] { id }, ct);
        if (lead is null)
        {
            return false;
        }

        lead.LeadStatusId = leadStatusId;
        await db.SaveChangesAsync(ct);
        return true;
    }
}
