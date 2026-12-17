using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace helpDesk.Models;

public enum TicketStatus
{
    [Display(Name = "Open")]
    Open = 0,

    [Display(Name = "In Progress")]
    InProgress = 1,

    [Display(Name = "Resolved")]
    Done = 2,

    [Display(Name = "Closed")]
    Closed = 3
}

public enum TicketPriority
{
    [Display(Name = "Low")]
    Low = 0,

    [Display(Name = "Medium")]
    Medium = 1,

    [Display(Name = "High")]
    High = 2
}

public enum TicketCategory
{
    [Display(Name = "Hardware")]
    Hardware = 0,

    [Display(Name = "Software")]
    Software = 1,

    [Display(Name = "Network")]
    Network = 2,

    [Display(Name = "Account & Access")]
    Account = 3,

    [Display(Name = "Other")]
    Other = 4
}

public enum UserRole
{
    [Display(Name = "Staff")]
    Staff = 0,

    [Display(Name = "Technician")]
    Technician = 1,

    [Display(Name = "Admin")]
    Admin = 2,

    [Display(Name = "Guest")]
    Guest = 3
}

public static class EnumExtensions
{
    public static string GetDisplayName(this Enum value)
    {
        var member = value.GetType().GetMember(value.ToString()).FirstOrDefault();
        var display = member?.GetCustomAttribute<DisplayAttribute>();
        return display?.Name ?? value.ToString();
    }
}