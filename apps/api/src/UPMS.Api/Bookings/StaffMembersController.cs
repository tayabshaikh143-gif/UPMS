using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UPMS.Api.Data;

namespace UPMS.Api.Bookings;

[ApiController]
[Route("api/staff-members")]
[Authorize(Roles = "Admin")]
public class StaffMembersController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly UserManager<AppUser> _users;
    private readonly AuditService _audit;

    public StaffMembersController(AppDbContext db, UserManager<AppUser> users, AuditService audit)
    {
        _db = db;
        _users = users;
        _audit = audit;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<StaffMemberDto>>> List()
    {
        var staff = await _db.StaffProfiles.AsNoTracking()
            .OrderBy(s => s.EmployeeNo)
            .Select(s => new StaffMemberDto(
                s.Id,
                s.UserId,
                s.User!.FullName,
                s.User!.Email ?? string.Empty,
                s.User!.PhoneNumber,
                s.EmployeeNo,
                s.Position,
                s.Active,
                s.Assignments.Count))
            .ToListAsync();

        return Ok(staff);
    }

    [HttpPost]
    public async Task<ActionResult<StaffMemberDto>> Create(CreateStaffMemberRequest request)
    {
        var fullName = request.FullName?.Trim() ?? string.Empty;
        var email = request.Email?.Trim().ToLowerInvariant() ?? string.Empty;
        var position = request.Position?.Trim() ?? string.Empty;
        var password = request.Password ?? string.Empty;

        if (string.IsNullOrWhiteSpace(fullName))
            return BadRequest(new { message = "Full name is required." });
        if (string.IsNullOrWhiteSpace(email))
            return BadRequest(new { message = "Email is required." });
        if (string.IsNullOrWhiteSpace(position))
            return BadRequest(new { message = "Position is required." });
        if (string.IsNullOrWhiteSpace(password))
            return BadRequest(new { message = "An initial password is required." });

        if (await _users.FindByEmailAsync(email) is not null)
            return Conflict(new { message = "An account with this email already exists." });

        var (employeeNo, employeeError) = await ResolveEmployeeNoAsync(request.EmployeeNo, null);
        if (employeeError is not null)
            return Conflict(new { message = employeeError });

        await using var transaction = await _db.Database.BeginTransactionAsync();

        var user = new AppUser
        {
            Id = Guid.NewGuid(),
            UserName = email,
            Email = email,
            FullName = fullName,
            PhoneNumber = string.IsNullOrWhiteSpace(request.Phone) ? null : request.Phone.Trim(),
            EmailConfirmed = true
        };

        var result = await _users.CreateAsync(user, password);
        if (!result.Succeeded)
        {
            await transaction.RollbackAsync();
            return BadRequest(new { message = string.Join(" ", result.Errors.Select(e => e.Description)) });
        }

        var roleResult = await _users.AddToRoleAsync(user, "Staff");
        if (!roleResult.Succeeded)
        {
            await transaction.RollbackAsync();
            return BadRequest(new { message = string.Join(" ", roleResult.Errors.Select(e => e.Description)) });
        }

        var profile = new StaffProfile
        {
            UserId = user.Id,
            EmployeeNo = employeeNo!,
            Position = position,
            Active = true
        };
        _db.StaffProfiles.Add(profile);
        _audit.Add(
            CurrentUserId(),
            "StaffCreated",
            "StaffProfile",
            profile.Id,
            $"{fullName} ({employeeNo}) added as {position}.");

        await _db.SaveChangesAsync();
        await transaction.CommitAsync();

        return Created($"/api/staff-members/{profile.Id}", new StaffMemberDto(
            profile.Id,
            user.Id,
            user.FullName,
            user.Email ?? string.Empty,
            user.PhoneNumber,
            profile.EmployeeNo,
            profile.Position,
            profile.Active,
            0));
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, UpdateStaffMemberRequest request)
    {
        var profile = await _db.StaffProfiles
            .Include(s => s.User)
            .FirstOrDefaultAsync(s => s.Id == id);
        if (profile?.User is null)
            return NotFound();

        var fullName = request.FullName?.Trim() ?? string.Empty;
        var position = request.Position?.Trim() ?? string.Empty;
        var email = request.Email?.Trim().ToLowerInvariant() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(fullName))
            return BadRequest(new { message = "Full name is required." });
        if (string.IsNullOrWhiteSpace(position))
            return BadRequest(new { message = "Position is required." });
        if (string.IsNullOrWhiteSpace(email))
            return BadRequest(new { message = "Email is required." });

        if (!string.Equals(email, profile.User.Email, StringComparison.OrdinalIgnoreCase))
        {
            var owner = await _users.FindByEmailAsync(email);
            if (owner is not null && owner.Id != profile.UserId)
                return Conflict(new { message = "An account with this email already exists." });

            var emailResult = await _users.SetEmailAsync(profile.User, email);
            if (!emailResult.Succeeded)
                return BadRequest(new { message = string.Join(" ", emailResult.Errors.Select(e => e.Description)) });

            var nameResult = await _users.SetUserNameAsync(profile.User, email);
            if (!nameResult.Succeeded)
                return BadRequest(new { message = string.Join(" ", nameResult.Errors.Select(e => e.Description)) });
        }

        var (employeeNo, employeeError) = await ResolveEmployeeNoAsync(request.EmployeeNo, profile.Id);
        if (employeeError is not null)
            return Conflict(new { message = employeeError });

        profile.User.FullName = fullName;
        profile.User.PhoneNumber = string.IsNullOrWhiteSpace(request.Phone) ? null : request.Phone.Trim();
        profile.EmployeeNo = employeeNo!;
        profile.Position = position;

        _audit.Add(
            CurrentUserId(),
            "StaffUpdated",
            "StaffProfile",
            profile.Id,
            $"{fullName} ({employeeNo}) updated.");

        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpPost("{id:guid}/status")]
    public async Task<IActionResult> SetStatus(Guid id, StaffMemberStatusRequest request)
    {
        var profile = await _db.StaffProfiles
            .Include(s => s.User)
            .FirstOrDefaultAsync(s => s.Id == id);
        if (profile?.User is null)
            return NotFound();

        if (profile.Active == request.Active)
            return NoContent();

        profile.Active = request.Active;
        profile.User.LockoutEnabled = true;
        profile.User.LockoutEnd = request.Active ? null : DateTimeOffset.MaxValue;

        var result = await _users.UpdateAsync(profile.User);
        if (!result.Succeeded)
            return BadRequest(new { message = string.Join(" ", result.Errors.Select(e => e.Description)) });

        _audit.Add(
            CurrentUserId(),
            request.Active ? "StaffActivated" : "StaffDeactivated",
            "StaffProfile",
            profile.Id,
            $"{profile.User.FullName} ({profile.EmployeeNo}) {(request.Active ? "activated" : "deactivated")}.");

        await _db.SaveChangesAsync();
        return NoContent();
    }

    private async Task<(string? Value, string? Error)> ResolveEmployeeNoAsync(string? requested, Guid? excludeProfileId)
    {
        var value = requested?.Trim();

        if (string.IsNullOrEmpty(value))
        {
            var suffix = 1;
            do
            {
                value = $"EMP-{suffix:000}";
                suffix++;
            } while (await EmployeeNoTakenAsync(value, excludeProfileId));

            return (value, null);
        }

        if (value.Length > 40)
            return (null, "Employee number must be 40 characters or fewer.");
        if (await EmployeeNoTakenAsync(value, excludeProfileId))
            return (null, "That employee number is already in use.");

        return (value, null);
    }

    private async Task<bool> EmployeeNoTakenAsync(string employeeNo, Guid? excludeProfileId)
    {
        var query = _db.StaffProfiles.AsQueryable();
        if (excludeProfileId.HasValue)
            query = query.Where(s => s.Id != excludeProfileId.Value);

        return await query.AnyAsync(s => s.EmployeeNo == employeeNo);
    }

    private Guid? CurrentUserId()
    {
        var raw = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(raw, out var id) ? id : null;
    }
}
