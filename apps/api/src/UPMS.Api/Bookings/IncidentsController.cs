using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UPMS.Api.Data;

namespace UPMS.Api.Bookings;

[ApiController]
[Route("api/incidents")]
[Authorize(Roles = "Admin,Staff")]
public class IncidentsController : ControllerBase
{
    private const int MaxDelayMinutes = 600;

    private readonly AppDbContext _db;
    private readonly BookingService _bookings;
    private readonly IClock _clock;
    private readonly AuditService _audit;

    public IncidentsController(AppDbContext db, BookingService bookings, IClock clock, AuditService audit)
    {
        _db = db;
        _bookings = bookings;
        _clock = clock;
        _audit = audit;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<IncidentDto>>> List(
        [FromQuery] bool includeResolved = false,
        CancellationToken cancellationToken = default)
    {
        var query = _db.Incidents.AsNoTracking()
            .Include(i => i.Trip!).ThenInclude(t => t.Route!).ThenInclude(r => r.Stops).ThenInclude(rs => rs.Stop)
            .Include(i => i.Trip!).ThenInclude(t => t.Bus)
            .Include(i => i.Trip!).ThenInclude(t => t.Bookings)
            .Include(i => i.Trip!).ThenInclude(t => t.OfflineTickets)
            .Include(i => i.ReportedBy)
            .Include(i => i.ReplacementBus)
            .AsSplitQuery()
            .AsQueryable();

        if (!includeResolved)
            query = query.Where(i => i.Status == IncidentStatus.Open);

        var incidents = await query
            .OrderByDescending(i => i.ReportedAt)
            .ToListAsync(cancellationToken);

        var previousBusIds = incidents
            .Where(i => i.PreviousBusId is not null)
            .Select(i => i.PreviousBusId!.Value)
            .Distinct()
            .ToList();
        var previousBuses = previousBusIds.Count == 0
            ? new Dictionary<Guid, string>()
            : await _db.Buses.AsNoTracking()
                .Where(b => previousBusIds.Contains(b.Id))
                .ToDictionaryAsync(b => b.Id, b => b.Registration, cancellationToken);

        var result = incidents
            .Select(i => ToDto(i, previousBuses))
            .ToList();

        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<IncidentDto>> Report(
        ReportIncidentRequest request,
        CancellationToken cancellationToken = default)
    {
        var description = request.Description?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(description))
            return BadRequest(new { message = "Describe what happened." });
        if (description.Length > 500)
            return BadRequest(new { message = "Description must be 500 characters or fewer." });

        int? proposedDelay = null;
        if (request.Type == IncidentType.Delay)
        {
            if (request.DelayMinutes is null or < 1 or > MaxDelayMinutes)
                return BadRequest(new { message = $"A delay needs 1 to {MaxDelayMinutes} minutes." });
            proposedDelay = request.DelayMinutes;
        }

        var trip = await _db.Trips
            .Include(t => t.Route)
            .FirstOrDefaultAsync(t => t.Id == request.TripId, cancellationToken);
        if (trip is null)
            return NotFound(new { message = "Trip not found." });
        if (trip.Status is TripStatus.Cancelled or TripStatus.Completed)
            return Conflict(new { message = "This trip is closed and cannot take an incident." });

        var alreadyOpen = await _db.Incidents.AnyAsync(
            i => i.TripId == trip.Id && i.Status == IncidentStatus.Open,
            cancellationToken);
        if (alreadyOpen)
            return Conflict(new { message = "This trip already has an open incident." });

        var now = _clock.Now;
        var incident = new Incident
        {
            TripId = trip.Id,
            Type = request.Type,
            Description = description,
            ProposedDelayMinutes = proposedDelay,
            Status = IncidentStatus.Open,
            ReportedByUserId = CurrentUserId() ?? Guid.Empty,
            ReportedAt = now
        };
        _db.Incidents.Add(incident);

        var label = request.Type == IncidentType.Delay ? "Delay" : "Breakdown";
        _audit.Add(
            CurrentUserId(),
            "IncidentReported",
            "Incident",
            incident.Id,
            $"{label} reported for {trip.Route?.Code ?? "trip"}: {description}");

        await NotifyAdminsAsync(
            $"{label} reported on {trip.Route?.Code ?? "a trip"}: {description}",
            trip.Id,
            now,
            cancellationToken);

        await _db.SaveChangesAsync(cancellationToken);

        var dto = await GetDtoAsync(incident.Id, cancellationToken);
        return Created($"/api/incidents/{incident.Id}", dto);
    }

    [HttpPost("{id:guid}/delay")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> ApplyDelay(
        Guid id,
        ApplyDelayRequest request,
        CancellationToken cancellationToken = default)
    {
        var incident = await LoadIncidentAsync(id, cancellationToken);
        if (incident?.Trip is null)
            return NotFound();
        if (incident.Status != IncidentStatus.Open)
            return Conflict(new { message = "This incident is already closed." });
        if (incident.Trip.Status is TripStatus.Cancelled or TripStatus.Completed)
            return Conflict(new { message = "This trip is closed." });
        if (request.Minutes is < 1 or > MaxDelayMinutes)
            return BadRequest(new { message = $"Delay must be 1 to {MaxDelayMinutes} minutes." });

        var now = _clock.Now;
        var trip = incident.Trip;
        var previous = trip.DepartureAt;
        trip.DepartureAt = previous.AddMinutes(request.Minutes);
        if (trip.Status == TripStatus.Scheduled)
            trip.Status = TripStatus.Delayed;

        incident.Status = IncidentStatus.Resolved;
        incident.ResolvedAt = now;
        incident.ResolutionNotes = string.IsNullOrWhiteSpace(request.Notes)
            ? $"Departure moved by {request.Minutes} minutes."
            : request.Notes.Trim();

        _audit.Add(
            CurrentUserId(),
            "TripDelayed",
            "Trip",
            trip.Id,
            $"{trip.Route?.Code ?? "Trip"} delayed by {request.Minutes} minutes (was {previous:dd MMM yyyy HH:mm}).");

        await NotifyPassengersAsync(
            trip,
            $"Your trip {trip.Route?.Code ?? string.Empty} is delayed by {request.Minutes} minutes. New departure: {trip.DepartureAt:dd MMM yyyy, h:mm tt}.",
            now,
            cancellationToken);

        await _db.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpPost("{id:guid}/replacement")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> AssignReplacement(
        Guid id,
        AssignReplacementRequest request,
        CancellationToken cancellationToken = default)
    {
        var incident = await LoadIncidentAsync(id, cancellationToken);
        if (incident?.Trip is null)
            return NotFound();
        if (incident.Status != IncidentStatus.Open)
            return Conflict(new { message = "This incident is already closed." });

        var trip = incident.Trip;
        if (trip.Status is TripStatus.Cancelled or TripStatus.Completed)
            return Conflict(new { message = "This trip is closed." });
        if (trip.BusId == request.BusId)
            return BadRequest(new { message = "That bus is already assigned to this trip." });

        var bus = await _db.Buses.FindAsync(new object?[] { request.BusId }, cancellationToken);
        if (bus is null)
            return BadRequest(new { message = "Bus not found." });
        if (!bus.Active)
            return BadRequest(new { message = "This bus is inactive." });

        var activePassengers = await ActivePassengerCountAsync(trip.Id, cancellationToken);
        if (bus.Capacity < activePassengers)
            return Conflict(new
            {
                message = $"Bus capacity ({bus.Capacity}) is lower than the {activePassengers} passenger(s) on this trip."
            });

        var now = _clock.Now;
        incident.PreviousBusId = trip.BusId;
        incident.ReplacementBusId = bus.Id;
        incident.Status = IncidentStatus.Resolved;
        incident.ResolvedAt = now;
        incident.ResolutionNotes = string.IsNullOrWhiteSpace(request.Notes)
            ? $"Replacement bus {bus.Registration} assigned."
            : request.Notes.Trim();

        trip.BusId = bus.Id;

        _audit.Add(
            CurrentUserId(),
            "ReplacementBusAssigned",
            "Trip",
            trip.Id,
            $"{bus.Registration} replaces the previous bus on {trip.Route?.Code ?? "trip"}; {activePassengers} booking(s) preserved.");

        await NotifyPassengersAsync(
            trip,
            $"A replacement bus ({bus.Registration}) has been assigned to your trip {trip.Route?.Code ?? string.Empty}. Your booking is unchanged.",
            now,
            cancellationToken);

        await _db.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpPost("{id:guid}/cancel-trip")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CancelTrip(
        Guid id,
        CancelTripFromIncidentRequest request,
        CancellationToken cancellationToken = default)
    {
        var incident = await LoadIncidentAsync(id, cancellationToken);
        if (incident?.Trip is null)
            return NotFound();
        if (incident.Status != IncidentStatus.Open)
            return Conflict(new { message = "This incident is already closed." });

        var trip = incident.Trip;
        if (trip.Status == TripStatus.Cancelled)
            return Conflict(new { message = "This trip is already cancelled." });

        var now = _clock.Now;
        var reason = string.IsNullOrWhiteSpace(request.Reason)
            ? "Cancelled after an operational incident."
            : request.Reason.Trim();

        trip.Status = TripStatus.Cancelled;
        trip.CancelledAt = now;
        trip.CancellationReason = reason;

        await _bookings.CancelTripBookingsAsync(trip.Id, CurrentUserId(), cancellationToken);

        incident.Status = IncidentStatus.Cancelled;
        incident.ResolvedAt = now;
        incident.ResolutionNotes = reason;

        _audit.Add(
            CurrentUserId(),
            "IncidentTripCancelled",
            "Trip",
            trip.Id,
            $"{trip.Route?.Code ?? "Trip"} cancelled from incident: {reason}");

        await _db.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpPost("{id:guid}/resolve")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Resolve(
        Guid id,
        ResolveIncidentRequest request,
        CancellationToken cancellationToken = default)
    {
        var incident = await LoadIncidentAsync(id, cancellationToken);
        if (incident is null)
            return NotFound();
        if (incident.Status != IncidentStatus.Open)
            return Conflict(new { message = "This incident is already closed." });

        incident.Status = IncidentStatus.Resolved;
        incident.ResolvedAt = _clock.Now;
        incident.ResolutionNotes = string.IsNullOrWhiteSpace(request.Notes)
            ? "Resolved without a change to the trip."
            : request.Notes.Trim();

        _audit.Add(
            CurrentUserId(),
            "IncidentResolved",
            "Incident",
            incident.Id,
            incident.ResolutionNotes);

        await _db.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    private async Task<Incident?> LoadIncidentAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _db.Incidents
            .Include(i => i.Trip!).ThenInclude(t => t.Route)
            .Include(i => i.Trip!).ThenInclude(t => t.Bus)
            .Include(i => i.ReportedBy)
            .Include(i => i.ReplacementBus)
            .FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
    }

    private async Task<IncidentDto?> GetDtoAsync(Guid id, CancellationToken cancellationToken)
    {
        var incident = await _db.Incidents.AsNoTracking()
            .Include(i => i.Trip!).ThenInclude(t => t.Route!).ThenInclude(r => r.Stops).ThenInclude(rs => rs.Stop)
            .Include(i => i.Trip!).ThenInclude(t => t.Bus)
            .Include(i => i.Trip!).ThenInclude(t => t.Bookings)
            .Include(i => i.Trip!).ThenInclude(t => t.OfflineTickets)
            .Include(i => i.ReportedBy)
            .Include(i => i.ReplacementBus)
            .AsSplitQuery()
            .FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
        if (incident is null)
            return null;

        var previousBuses = new Dictionary<Guid, string>();
        if (incident.PreviousBusId is { } previousId)
        {
            var registration = await _db.Buses.AsNoTracking()
                .Where(b => b.Id == previousId)
                .Select(b => b.Registration)
                .FirstOrDefaultAsync(cancellationToken);
            if (registration is not null)
                previousBuses[previousId] = registration;
        }

        return ToDto(incident, previousBuses);
    }

    private static IncidentDto ToDto(Incident incident, IReadOnlyDictionary<Guid, string> previousBuses)
    {
        var trip = incident.Trip!;
        var stops = trip.Route?.Stops.OrderBy(rs => rs.Sequence).ToList() ?? new List<RouteStop>();
        var activePassengers =
            trip.Bookings.Count(b => b.Status is BookingStatus.Reserved or BookingStatus.Confirmed or BookingStatus.Boarded) +
            trip.OfflineTickets.Count(t => t.Status is OfflineTicketStatus.Issued or OfflineTicketStatus.Boarded);

        string? previousBus = null;
        if (incident.PreviousBusId is { } previousId)
            previousBuses.TryGetValue(previousId, out previousBus);

        return new IncidentDto(
            incident.Id,
            trip.Id,
            trip.Route?.Code ?? string.Empty,
            trip.Route?.Name ?? string.Empty,
            stops.FirstOrDefault()?.Stop?.Name ?? string.Empty,
            stops.LastOrDefault()?.Stop?.Name ?? string.Empty,
            trip.DepartureAt,
            trip.Bus?.Registration,
            incident.Type,
            incident.Description,
            incident.ProposedDelayMinutes,
            incident.Status,
            incident.ReportedBy?.FullName ?? "Staff",
            incident.ReportedAt,
            previousBus,
            incident.ReplacementBus?.Registration,
            incident.ResolvedAt,
            incident.ResolutionNotes,
            activePassengers);
    }

    private async Task<int> ActivePassengerCountAsync(Guid tripId, CancellationToken cancellationToken)
    {
        var bookings = await _db.Bookings.CountAsync(
            b => b.TripId == tripId &&
                 (b.Status == BookingStatus.Reserved || b.Status == BookingStatus.Confirmed || b.Status == BookingStatus.Boarded),
            cancellationToken);
        var offline = await _db.OfflineTickets.CountAsync(
            t => t.TripId == tripId &&
                 (t.Status == OfflineTicketStatus.Issued || t.Status == OfflineTicketStatus.Boarded),
            cancellationToken);
        return bookings + offline;
    }

    private async Task NotifyPassengersAsync(
        Trip trip,
        string message,
        DateTime now,
        CancellationToken cancellationToken)
    {
        var passengerIds = await _db.Bookings
            .Where(b => b.TripId == trip.Id &&
                        (b.Status == BookingStatus.Reserved || b.Status == BookingStatus.Confirmed || b.Status == BookingStatus.Boarded))
            .Select(b => b.PassengerId)
            .Distinct()
            .ToListAsync(cancellationToken);

        foreach (var passengerId in passengerIds)
        {
            _db.Notifications.Add(new Notification
            {
                RecipientId = passengerId,
                TripId = trip.Id,
                Message = message,
                Channel = NotificationChannel.InApp,
                SentAt = now
            });
        }
    }

    private async Task NotifyAdminsAsync(
        string message,
        Guid tripId,
        DateTime now,
        CancellationToken cancellationToken)
    {
        var adminRoleId = await _db.Roles
            .Where(r => r.Name == "Admin")
            .Select(r => r.Id)
            .FirstOrDefaultAsync(cancellationToken);
        if (adminRoleId == Guid.Empty)
            return;

        var adminIds = await _db.UserRoles
            .Where(ur => ur.RoleId == adminRoleId)
            .Select(ur => ur.UserId)
            .ToListAsync(cancellationToken);

        foreach (var adminId in adminIds)
        {
            _db.Notifications.Add(new Notification
            {
                RecipientId = adminId,
                TripId = tripId,
                Message = message,
                Channel = NotificationChannel.InApp,
                SentAt = now
            });
        }
    }

    private Guid? CurrentUserId()
    {
        var raw = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(raw, out var id) ? id : null;
    }
}
