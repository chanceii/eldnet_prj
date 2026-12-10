using System.ComponentModel.DataAnnotations;

namespace helpDesk.Models;

public class Ticket
{
    public int Id { get; set; }

    [Required, StringLength(160)]
    public string Subject { get; set; } = string.Empty;

    [Required, StringLength(4000)]
    public string Description { get; set; } = string.Empty;

    public TicketCategory Category { get; set; } = TicketCategory.Software;
    public TicketPriority Priority { get; set; } = TicketPriority.Medium;
    public TicketStatus Status { get; set; } = TicketStatus.Open;

    [StringLength(2000)]
    public string? Resolution { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ResolvedAt { get; set; }

    public int RequesterId { get; set; }
    public AppUser? Requester { get; set; }

    public int? TechnicianId { get; set; }
    public AppUser? Technician { get; set; }

    public List<TicketComment> Comments { get; set; } = new();

    public List<StatusChange> History { get; set; } = new();
}