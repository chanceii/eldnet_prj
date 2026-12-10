using System.ComponentModel.DataAnnotations;

namespace helpDesk.Models;

public class AppUser
{
    public int Id { get; set; }

    [Required, StringLength(120)]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Department { get; set; } = string.Empty;

    public UserRole Role { get; set; } = UserRole.Employee;

    public List<Ticket> RequestedTickets { get; set; } = new();
    public List<Ticket> AssignedTickets { get; set; } = new();
    public bool IsActive { get; set; } = true;
}