namespace UPMS.Api.Bookings;

public record StaffMemberDto(
    Guid Id,
    Guid UserId,
    string FullName,
    string Email,
    string? Phone,
    string EmployeeNo,
    string Position,
    bool Active,
    int AssignedTrips);

public record CreateStaffMemberRequest(
    string FullName,
    string Email,
    string? Phone,
    string? EmployeeNo,
    string? Position,
    string Password);

public record UpdateStaffMemberRequest(
    string FullName,
    string Email,
    string? Phone,
    string? EmployeeNo,
    string? Position);

public record StaffMemberStatusRequest(bool Active);
