using System.ComponentModel.DataAnnotations;
namespace helpDesk.Models;

public enum RequestStatus { Pending = 0, Converted = 1, Rejected = 2 }

public class TicketRequest
{
    public int Id { get; set; }
    [StringLength(120)] public string Name { get; set; } = "";
    [StringLength(150)] public string Email { get; set; } = "";
    [StringLength(100)] public string Department { get; set; } = "";
    public TicketCategory Category { get; set; }
    [StringLength(160)] public string Subject { get; set; } = "";
    [StringLength(4000)] public string Description { get; set; } = "";
    public RequestStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ProcessedAt { get; set; }
    public int? ProcessedById { get; set; }
    [StringLength(500)] public string? RejectReason { get; set; }
    public int? TicketId { get; set; }
    public Ticket? Ticket { get; set; }
}