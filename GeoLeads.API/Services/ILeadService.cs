using GeoLeads.API.Dtos;

namespace GeoLeads.API.Services;

public interface ILeadService
{
    Task<List<LeadSummaryDto>> GetSummariesAsync(CancellationToken ct = default);

    Task<LeadDetailDto?> GetDetailAsync(int id, CancellationToken ct = default);

    Task<bool> UpdateStatusAsync(int id, int leadStatusId, CancellationToken ct = default);
}
