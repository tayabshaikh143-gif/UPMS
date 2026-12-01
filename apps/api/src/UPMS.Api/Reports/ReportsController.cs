using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UPMS.Api.Data;

namespace UPMS.Api.Reports;

[ApiController]
[Route("api/reports")]
[Authorize(Roles = "Admin")]
public class ReportsController : ControllerBase
{
    private const int MaxRangeDays = 366;

    private readonly AppDbContext _db;

    public ReportsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet("summary")]
    public async Task<ActionResult<ReportSummaryDto>> Summary(
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        CancellationToken cancellationToken = default)
    {
        var (start, end) = ResolveRange(from, to);
        if (start is null || end is null)
            return BadRequest(new { message = $"Use a date range of up to {MaxRangeDays} days." });

        var trips = await LoadTripsAsync(start.Value, end.Value, cancellationToken);
        var incidents = await _db.Incidents.CountAsync(
            i => i.ReportedAt >= start.Value && i.ReportedAt < end.Value.AddDays(1),
            cancellationToken);

        var metrics = trips.Select(BuildMetric).ToList();
        var capacity = metrics.Where(m => m.Trip.Status != TripStatus.Cancelled).Sum(m => m.Capacity);
        var seatsSold = metrics.Where(m => m.Trip.Status != TripStatus.Cancelled).Sum(m => m.SeatsSold);

        var summary = new ReportSummaryDto(
            start.Value,
            end.Value,
            trips.Count,
            trips.Count(t => t.Status == TripStatus.Cancelled),
            trips.Count(t => t.Status == TripStatus.Completed),
            capacity,
            seatsSold,
            Occupancy(seatsSold, capacity),
            metrics.Sum(m => m.Bookings),
            metrics.Sum(m => m.Boarded),
            metrics.Sum(m => m.CancelledBookings),
            metrics.Sum(m => m.NoShows),
            metrics.Sum(m => m.OfflineTickets),
            incidents,
            metrics.Sum(m => m.Gross),
            metrics.Sum(m => m.Refunds),
            metrics.Sum(m => m.Gross - m.Refunds),
            metrics.Sum(m => m.OfflineRevenue));

        return Ok(summary);
    }

    [HttpGet("routes")]
    public async Task<ActionResult<IReadOnlyList<RouteReportDto>>> Routes(
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        CancellationToken cancellationToken = default)
    {
        var (start, end) = ResolveRange(from, to);
        if (start is null || end is null)
            return BadRequest(new { message = $"Use a date range of up to {MaxRangeDays} days." });

        var trips = await LoadTripsAsync(start.Value, end.Value, cancellationToken);
        var metrics = trips.Select(BuildMetric).ToList();

        var rows = metrics
            .GroupBy(m => new { m.Trip.RouteId, Code = m.Trip.Route?.Code ?? string.Empty, Name = m.Trip.Route?.Name ?? string.Empty })
            .Select(group =>
            {
                var open = group.Where(m => m.Trip.Status != TripStatus.Cancelled).ToList();
                var capacity = open.Sum(m => m.Capacity);
                var sold = open.Sum(m => m.SeatsSold);
                return new RouteReportDto(
                    group.Key.RouteId,
                    group.Key.Code,
                    group.Key.Name,
                    group.Count(),
                    capacity,
                    sold,
                    Occupancy(sold, capacity),
                    group.Sum(m => m.Gross),
                    group.Sum(m => m.Refunds),
                    group.Sum(m => m.Gross - m.Refunds));
            })
            .OrderByDescending(row => row.GrossFares)
            .ThenBy(row => row.Code)
            .ToList();

        return Ok(rows);
    }

    [HttpGet("vendors")]
    public async Task<ActionResult<IReadOnlyList<VendorReportDto>>> Vendors(
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        CancellationToken cancellationToken = default)
    {
        var (start, end) = ResolveRange(from, to);
        if (start is null || end is null)
            return BadRequest(new { message = $"Use a date range of up to {MaxRangeDays} days." });

        var trips = await LoadTripsAsync(start.Value, end.Value, cancellationToken);
        var metrics = trips
            .Select(BuildMetric)
            .Where(m => m.Trip.Bus?.VendorId is not null)
            .ToList();

        var rows = metrics
            .GroupBy(m => new
            {
                VendorId = m.Trip.Bus!.VendorId!.Value,
                Name = m.Trip.Bus.Vendor?.Name ?? string.Empty,
                Subscription = m.Trip.Bus.Vendor?.MonthlySubscription ?? 0m,
                Status = (int)(m.Trip.Bus.Vendor?.SubscriptionStatus ?? SettlementStatus.Pending)
            })
            .Select(group =>
            {
                var open = group.Where(m => m.Trip.Status != TripStatus.Cancelled).ToList();
                var capacity = open.Sum(m => m.Capacity);
                var sold = open.Sum(m => m.SeatsSold);
                return new VendorReportDto(
                    group.Key.VendorId,
                    group.Key.Name,
                    group.Count(),
                    capacity,
                    sold,
                    Occupancy(sold, capacity),
                    group.Sum(m => m.Gross),
                    group.Sum(m => m.Refunds),
                    group.Sum(m => m.Gross - m.Refunds),
                    group.Key.Subscription,
                    group.Key.Status);
            })
            .OrderByDescending(row => row.GrossFares)
            .ThenBy(row => row.Name)
            .ToList();

        return Ok(rows);
    }

    [HttpGet("trips")]
    public async Task<ActionResult<IReadOnlyList<TripReportDto>>> Trips(
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        CancellationToken cancellationToken = default)
    {
        var (start, end) = ResolveRange(from, to);
        if (start is null || end is null)
            return BadRequest(new { message = $"Use a date range of up to {MaxRangeDays} days." });

        var trips = await LoadTripsAsync(start.Value, end.Value, cancellationToken);

        var rows = trips
            .Select(BuildMetric)
            .OrderBy(m => m.Trip.DepartureAt)
            .Select(m => new TripReportDto(
                m.Trip.Id,
                m.Trip.Route?.Code ?? string.Empty,
                m.Trip.Route?.Name ?? string.Empty,
                m.Trip.DepartureAt,
                m.Trip.Bus?.Registration,
                (int)(m.Trip.Bus?.Ownership ?? Ownership.University),
                m.Trip.Bus?.Vendor?.Name,
                (int)m.Trip.Status,
                m.Capacity,
                m.SeatsSold,
                Occupancy(m.SeatsSold, m.Capacity),
                m.Gross,
                m.Refunds,
                m.Gross - m.Refunds,
                m.Bookings,
                m.CancelledBookings,
                m.NoShows,
                m.OfflineTickets))
            .ToList();

        return Ok(rows);
    }

    private async Task<List<Trip>> LoadTripsAsync(DateTime from, DateTime to, CancellationToken cancellationToken)
    {
        var start = from.Date;
        var endExclusive = to.Date.AddDays(1);

        return await _db.Trips.AsNoTracking()
            .Include(t => t.Route)
            .Include(t => t.Bus).ThenInclude(b => b!.Vendor)
            .Include(t => t.Bookings).ThenInclude(b => b.Refund)
            .Include(t => t.OfflineTickets)
            .Where(t => t.DepartureAt >= start && t.DepartureAt < endExclusive)
            .AsSplitQuery()
            .OrderBy(t => t.DepartureAt)
            .ToListAsync(cancellationToken);
    }

    private static TripMetric BuildMetric(Trip trip)
    {
        var bookings = trip.Bookings;
        var offline = trip.OfflineTickets;

        var seatsSold = bookings.Count(b =>
                            b.Status is BookingStatus.Reserved or BookingStatus.Confirmed or BookingStatus.Boarded) +
                        offline.Count(t =>
                            t.Status is OfflineTicketStatus.Issued or OfflineTicketStatus.Boarded);

        var bookingGross = bookings
            .Where(b => b.PaymentStatus is PaymentStatus.Paid or PaymentStatus.Approved or PaymentStatus.Refunded)
            .Sum(b => b.Amount);
        var offlineGross = offline
            .Where(t => t.PaymentStatus is PaymentStatus.Paid or PaymentStatus.Refunded)
            .Sum(t => t.Amount);

        var refunds = bookings
                          .Where(b => b.Refund is { Status: RefundStatus.Processed })
                          .Sum(b => b.Refund!.Amount) +
                      offline
                          .Where(t => t.PaymentStatus == PaymentStatus.Refunded)
                          .Sum(t => t.Amount);

        return new TripMetric(
            trip,
            trip.Bus?.Capacity ?? 0,
            seatsSold,
            bookingGross + offlineGross,
            refunds,
            bookings.Count,
            bookings.Count(b => b.Status == BookingStatus.Boarded),
            bookings.Count(b => b.Status == BookingStatus.Cancelled),
            bookings.Count(b => b.Status == BookingStatus.Expired),
            offline.Count,
            offlineGross);
    }

    private static double Occupancy(int seatsSold, int capacity) =>
        capacity <= 0 ? 0 : Math.Round((double)seatsSold / capacity * 100, 1);

    private static (DateTime? Start, DateTime? End) ResolveRange(DateTime? from, DateTime? to)
    {
        var today = DateTime.Today;
        var start = (from ?? new DateTime(today.Year, today.Month, 1)).Date;
        var end = (to ?? new DateTime(today.Year, today.Month, 1).AddMonths(1).AddDays(-1)).Date;

        if (end < start)
            return (null, null);
        if ((end - start).TotalDays > MaxRangeDays)
            return (null, null);

        return (start, end);
    }

    private sealed record TripMetric(
        Trip Trip,
        int Capacity,
        int SeatsSold,
        decimal Gross,
        decimal Refunds,
        int Bookings,
        int Boarded,
        int CancelledBookings,
        int NoShows,
        int OfflineTickets,
        decimal OfflineRevenue);
}
