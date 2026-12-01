using helpDesk.Models;

namespace helpDesk.Data;

public class HelpDeskStore
{
    private int _nextUserId = 1;
    private int _nextTicketId = 1;
    private int _nextCommentId = 1;

    public List<AppUser> Users { get; } = new();
    public List<Ticket> Tickets { get; } = new();
    public List<TicketComment> Comments { get; } = new();

    public void HydrateNavigation()
    {
        foreach (var u in Users)
        {
            u.RequestedTickets = Tickets.Where(t => t.RequesterId == u.Id).ToList();
            u.AssignedTickets = Tickets.Where(t => t.TechnicianId == u.Id).ToList();
        }

        foreach (var t in Tickets)
        {
            t.Requester = Users.FirstOrDefault(u => u.Id == t.RequesterId);
            t.Technician = t.TechnicianId.HasValue
                ? Users.FirstOrDefault(u => u.Id == t.TechnicianId.Value)
                : null;
            t.Comments = Comments
                .Where(c => c.TicketId == t.Id)
                .Select(c =>
                {
                    c.Author = c.AuthorId.HasValue
                        ? Users.FirstOrDefault(u => u.Id == c.AuthorId.Value)
                        : null;
                    return c;
                })
                .ToList();
        }
    }

    public Ticket AddTicket(Ticket ticket)
    {
        ticket.Id = _nextTicketId++;
        ticket.CreatedAt = DateTime.UtcNow;
        if (string.IsNullOrWhiteSpace(ticket.Subject))
            ticket.Subject = "Untitled ticket";

        Tickets.Add(ticket);
        HydrateNavigation();
        return ticket;
    }

    public void AddComment(int ticketId, string text, int? authorId = null)
    {
        if (string.IsNullOrWhiteSpace(text)) return;

        Comments.Add(new TicketComment
        {
            Id = _nextCommentId++,
            TicketId = ticketId,
            AuthorId = authorId ?? Users.FirstOrDefault(u => u.Role == UserRole.Technician)?.Id,
            Text = text.Trim(),
            CreatedAt = DateTime.UtcNow
        });
        HydrateNavigation();
    }

    public void SaveResolution(int ticketId, string? resolution)
    {
        var ticket = Tickets.FirstOrDefault(t => t.Id == ticketId);
        if (ticket is null) return;

        ticket.Resolution = string.IsNullOrWhiteSpace(resolution) ? null : resolution.Trim();
        if (!string.IsNullOrWhiteSpace(ticket.Resolution) && ticket.Status != TicketStatus.Closed)
        {
            ticket.Status = TicketStatus.Done;
            ticket.ResolvedAt ??= DateTime.UtcNow;
        }
        HydrateNavigation();
    }

    public void UpdateTicket(int ticketId, int? technicianId, TicketStatus status)
    {
        var ticket = Tickets.FirstOrDefault(t => t.Id == ticketId);
        if (ticket is null) return;

        ticket.TechnicianId = technicianId;
        ticket.Status = status;
        if (status is TicketStatus.Done or TicketStatus.Closed)
            ticket.ResolvedAt ??= DateTime.UtcNow;
        else
            ticket.ResolvedAt = null;

        HydrateNavigation();
    }

    public AppUser AddUser(AppUser user)
    {
        user.Id = _nextUserId++;
        Users.Add(user);
        HydrateNavigation();
        return user;
    }
}