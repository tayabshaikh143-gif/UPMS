using UPMS.Api.Data;

namespace UPMS.Api.Bookings;

public record IncidentDto(
    Guid Id,
    Guid TripId,
    string RouteCode,
    string RouteName,
    string Origin,
    string Destination,
    DateTime DepartureAt,
    string? BusRegistration,
    IncidentType Type,
    string Description,
    int? ProposedDelayMinutes,
    IncidentStatus Status,
    string ReportedByName,
    DateTime ReportedAt,
    string? PreviousBusRegistration,
    string? ReplacementBusRegistration,
    DateTime? ResolvedAt,
    string? ResolutionNotes,
    int ActivePassengers);

public record ReportIncidentRequest(
    Guid TripId,
    IncidentType Type,
    string Description,
    int? DelayMinutes = null);

public record ApplyDelayRequest(int Minutes, string? Notes = null);

public record AssignReplacementRequest(Guid BusId, string? Notes = null);

public record CancelTripFromIncidentRequest(string? Reason = null);

public record ResolveIncidentRequest(string? Notes = null);
