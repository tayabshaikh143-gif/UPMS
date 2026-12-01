using UPMS.Api.Data;

namespace UPMS.Api.Reports;

public record ReportSummaryDto(
    DateTime From,
    DateTime To,
    int Trips,
    int CancelledTrips,
    int CompletedTrips,
    int Capacity,
    int SeatsSold,
    double Occupancy,
    int Bookings,
    int Boarded,
    int CancelledBookings,
    int NoShows,
    int OfflineTickets,
    int Incidents,
    decimal GrossFares,
    decimal Refunds,
    decimal NetFares,
    decimal OfflineRevenue);

public record RouteReportDto(
    Guid RouteId,
    string Code,
    string Name,
    int Trips,
    int Capacity,
    int SeatsSold,
    double Occupancy,
    decimal GrossFares,
    decimal Refunds,
    decimal NetFares);

public record VendorReportDto(
    Guid VendorId,
    string Name,
    int Trips,
    int Capacity,
    int SeatsSold,
    double Occupancy,
    decimal GrossFares,
    decimal Refunds,
    decimal NetFares,
    decimal MonthlySubscription,
    int SubscriptionStatus);

public record TripReportDto(
    Guid TripId,
    string RouteCode,
    string RouteName,
    DateTime DepartureAt,
    string? BusRegistration,
    int Ownership,
    string? VendorName,
    int Status,
    int Capacity,
    int SeatsSold,
    double Occupancy,
    decimal GrossFares,
    decimal Refunds,
    decimal NetFares,
    int Bookings,
    int CancelledBookings,
    int NoShows,
    int OfflineTickets);
