using System.ComponentModel.DataAnnotations;

namespace helpDesk.Models;

public class TicketComment
{
    public int Id { get; set; }

    public int TicketId { get; set; }
    public Ticket? Ticket { get; set; }

    public int? AuthorId { get; set; }
    public AppUser? Author { get; set; }

    [Required, StringLength(2000)]
    public string Text { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}