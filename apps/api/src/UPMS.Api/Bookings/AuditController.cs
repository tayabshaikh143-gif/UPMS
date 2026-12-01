using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UPMS.Api.Data;

namespace UPMS.Api.Bookings;

[ApiController]
[Route("api/audit")]
[Authorize(Roles = "Admin")]
public class AuditController : ControllerBase
{
    private readonly AppDbContext _db;

    public AuditController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<AuditLogDto>>> List([FromQuery] int take = 100)
    {
        take = Math.Clamp(take, 1, 500);
        var logs = await _db.AuditLogs.AsNoTracking()
            .OrderByDescending(a => a.At)
            .Take(take)
            .ToListAsync();

        // Older rows only carry the actor id, so resolve names for display.
        var actorIds = logs
            .Where(a => a.ActorName == null && a.ActorId != null)
            .Select(a => a.ActorId!.Value)
            .Distinct()
            .ToList();
        var names = actorIds.Count == 0
            ? new Dictionary<Guid, string>()
            : await _db.Users.AsNoTracking()
                .Where(u => actorIds.Contains(u.Id))
                .ToDictionaryAsync(u => u.Id, u => u.FullName);

        var result = logs.Select(a => new AuditLogDto(
            a.Id,
            a.ActorId,
            a.ActorName ?? (a.ActorId is { } id && names.TryGetValue(id, out var name) ? name : null),
            a.Action,
            a.Entity,
            a.EntityId,
            a.Details,
            a.At)).ToList();

        return Ok(result);
    }
}

public record AuditLogDto(
    Guid Id,
    Guid? ActorId,
    string? ActorName,
    string Action,
    string Entity,
    Guid? EntityId,
    string? Details,
    DateTime At);
