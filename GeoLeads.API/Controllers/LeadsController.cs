using GeoLeads.API.Dtos;
using GeoLeads.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace GeoLeads.API.Controllers;

[ApiController]
[Route("api/leads")]
public class LeadsController(ILeadService leadService) : ControllerBase
{
    [HttpGet]
    public async Task<List<LeadSummaryDto>> GetAll(CancellationToken ct)
        => await leadService.GetSummariesAsync(ct);

    [HttpGet("{id:int}")]
    public async Task<ActionResult<LeadDetailDto>> GetById(int id, CancellationToken ct)
    {
        var lead = await leadService.GetDetailAsync(id, ct);
        return lead is null ? NotFound() : lead;
    }

    [HttpPatch("{id:int}/status")]
    public async Task<ActionResult<bool>> UpdateStatus(int id, UpdateLeadStatusRequest request, CancellationToken ct)
    {
        var updated = await leadService.UpdateStatusAsync(id, request.LeadStatusId, ct);
        if (!updated)
        {
            return NotFound();
        }

        return true;
    }
}
