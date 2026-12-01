using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using UPMS.Api.Data;

namespace UPMS.Api.Bookings;

/// <summary>
/// Stops a deactivated staff account from using the boarding console with a
/// token that was issued before the account was switched off. Administrators
/// are not staff profiles, so they always pass.
/// </summary>
public class ActiveStaffFilter : IAsyncActionFilter
{
    private readonly AppDbContext _db;

    public ActiveStaffFilter(AppDbContext db)
    {
        _db = db;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var principal = context.HttpContext.User;
        if (principal.IsInRole("Admin"))
        {
            await next();
            return;
        }

        var raw = principal.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(raw, out var userId) ||
            !await _db.StaffProfiles.AnyAsync(s => s.UserId == userId && s.Active))
        {
            context.Result = new ObjectResult(new { message = "This staff account is deactivated." })
            {
                StatusCode = StatusCodes.Status403Forbidden
            };
            return;
        }

        await next();
    }
}
