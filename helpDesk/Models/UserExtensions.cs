using System.Security.Claims;

namespace helpDesk.Models;

public static class UserExtensions
{
    public static int UserId(this ClaimsPrincipal u) => int.Parse(u.FindFirstValue(ClaimTypes.NameIdentifier)!);
    public static bool IsAdmin(this ClaimsPrincipal u) => u.IsInRole(nameof(UserRole.Admin));
    public static bool IsStaff(this ClaimsPrincipal u) => u.IsInRole(nameof(UserRole.Staff));

    public static bool CanSee(this ClaimsPrincipal u, Ticket t) => !u.IsStaff() || t.RequesterId == u.UserId();

    public static bool CanWork(this ClaimsPrincipal u, Ticket t) =>
        u.IsAdmin() || (u.IsInRole(nameof(UserRole.Technician)) && t.TechnicianId == u.UserId());
}