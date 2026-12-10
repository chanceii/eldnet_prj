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

    public List<StatusChange> StatusChanges { get; } = new();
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
            t.History = StatusChanges.Where(s => s.TicketId == t.Id).OrderBy(s => s.ChangedAt).ToList();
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

    private void ChangeStatus(Ticket ticket, TicketStatus to)
    {
        if (ticket.Status == to) return;
            StatusChanges.Add(new StatusChange
        {
            TicketId = ticket.Id,
            From = ticket.Status,
            To = to,
            ChangedAt = DateTime.UtcNow
        });
        ticket.Status = to;
    }
    public string? SaveResolution(int ticketId, string? resolution)
    {
        var ticket = Tickets.FirstOrDefault(t => t.Id == ticketId);
        if (ticket is null) return "Ticket not found.";

        if (string.IsNullOrWhiteSpace(resolution))
            return ticket.Status == TicketStatus.Closed
                ? "The resolution record of a closed ticket cannot be deleted."
                : "Resolution details are required.";

        ticket.Resolution = resolution.Trim();
        if (ticket.Status != TicketStatus.Closed)
        {
            ChangeStatus(ticket, TicketStatus.Done);
            ticket.ResolvedAt ??= DateTime.UtcNow;
        }
        HydrateNavigation();
        return null;
    }

    public string? UpdateTicket(int ticketId, int? technicianId, TicketStatus status)
    {
        var ticket = Tickets.FirstOrDefault(t => t.Id == ticketId);
        if (ticket is null) return "Ticket not found.";

        if (technicianId.HasValue && technicianId != ticket.TechnicianId)
        {
            var tech = Users.FirstOrDefault(u => u.Id == technicianId.Value && u.Role == UserRole.Technician);
            if (tech is null) return "The selected technician does not exist.";
            if (!tech.IsActive) return "Tickets cannot be assigned to an inactive technician.";
        }

        if (status != ticket.Status)
        {
            if (ticket.Status == TicketStatus.Open && status == TicketStatus.Closed)
                return "A ticket cannot move directly from Open to Closed.";
            if (status == TicketStatus.Done && string.IsNullOrWhiteSpace(ticket.Resolution))
                return "Resolution details are required before a ticket can be marked Resolved.";
        }

        ticket.TechnicianId = technicianId;
        ChangeStatus(ticket, status);
        if (status is TicketStatus.Done or TicketStatus.Closed)
            ticket.ResolvedAt ??= DateTime.UtcNow;
        else
            ticket.ResolvedAt = null;

        HydrateNavigation();
        return null;
    }

    public AppUser AddUser(AppUser user)
    {
        user.Id = _nextUserId++;
        Users.Add(user);
        HydrateNavigation();
        return user;
    }

    public bool EmailExists(string email, int exceptUserId = 0) =>
    Users.Any(u => u.Id != exceptUserId &&
                   string.Equals(u.Email, email.Trim(), StringComparison.OrdinalIgnoreCase));

    public bool UpdateUser(AppUser updated)
    {
        var user = Users.FirstOrDefault(u => u.Id == updated.Id);
        if (user is null) return false;

        user.FullName = updated.FullName.Trim();
        user.Email = updated.Email.Trim();
        user.Department = updated.Department.Trim();
        user.Role = updated.Role;
        user.IsActive = updated.IsActive;
        HydrateNavigation();
        return true;
    }

    public List<AppUser> UsersWithOpenTickets() =>
        Users.Where(u => u.RequestedTickets.Any(t =>
                t.Status is TicketStatus.Open or TicketStatus.InProgress))
             .OrderBy(u => u.FullName)
             .ToList();
}