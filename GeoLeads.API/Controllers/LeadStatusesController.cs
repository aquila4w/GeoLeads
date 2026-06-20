using GeoLeads.API.Dtos;
using GeoLeads.Data.Context;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GeoLeads.API.Controllers;

[ApiController]
[Route("api/lead-statuses")]
public class LeadStatusesController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<List<LeadStatusDto>> GetAll(CancellationToken ct)
        => await db.LeadStatuses.AsNoTracking()
            .Select(s => new LeadStatusDto(s.Id, s.Status))
            .ToListAsync(ct);
}
