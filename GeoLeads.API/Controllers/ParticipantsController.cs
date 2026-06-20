using GeoLeads.API.Dtos;
using GeoLeads.Data.Context;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GeoLeads.API.Controllers;

[ApiController]
[Route("api/participants")]
public class ParticipantsController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<List<ParticipantDto>> GetAll(CancellationToken ct)
        => await db.Participants.AsNoTracking()
            .Select(p => new ParticipantDto(p.Id, p.FirstName, p.LastName, p.Email, p.PhoneNumber))
            .ToListAsync(ct);

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ParticipantDto>> GetById(int id, CancellationToken ct)
    {
        var participant = await db.Participants.AsNoTracking()
            .Where(p => p.Id == id)
            .Select(p => new ParticipantDto(p.Id, p.FirstName, p.LastName, p.Email, p.PhoneNumber))
            .FirstOrDefaultAsync(ct);

        return participant is null ? NotFound() : participant;
    }
}
