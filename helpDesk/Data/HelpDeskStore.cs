    using helpDesk.Models;
using helpDesk.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace helpDesk.Data;

public class HelpDeskStore
{
    private readonly HelpDeskDbContext _db;

    public HelpDeskStore(HelpDeskDbContext db) => _db = db;

    public IQueryable<AppUser> Users => _db.Users
        .AsNoTracking()
        .Include(u => u.RequestedTickets)
        .Include(u => u.AssignedTickets)
        .AsSplitQuery()
        .OrderBy(u => u.Id);

    public IQueryable<Ticket> Tickets => _db.Tickets
        .AsNoTracking()
        .Include(t => t.Requester)
        .Include(t => t.Technician)
        .Include(t => t.Comments).ThenInclude(c => c.Author)
        .Include(t => t.History)
        .AsSplitQuery();

    // Kept so the controllers don't change; EF loads related data itself now.

    public Ticket AddTicket(Ticket ticket)
    {
        ticket.Id = 0;
        ticket.CreatedAt = DateTime.UtcNow;
        if (string.IsNullOrWhiteSpace(ticket.Subject))
            ticket.Subject = "Untitled ticket";

        _db.Tickets.Add(ticket);
        _db.SaveChanges();
        return ticket;
    }

    public void AddComment(int ticketId, string text, int? authorId = null)
    {
        if (string.IsNullOrWhiteSpace(text)) return;
        if (!_db.Tickets.Any(t => t.Id == ticketId)) return;

        authorId ??= _db.Users
            .Where(u => u.Role == UserRole.Technician)
            .OrderBy(u => u.Id)
            .Select(u => (int?)u.Id)
            .FirstOrDefault();

        _db.Comments.Add(new TicketComment
        {
            TicketId = ticketId,
            AuthorId = authorId,
            Text = text.Trim(),
            CreatedAt = DateTime.UtcNow
        });
        _db.SaveChanges();
    }

    private void ChangeStatus(Ticket ticket, TicketStatus to)
    {
        if (ticket.Status == to) return;
        _db.StatusChanges.Add(new StatusChange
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
        var ticket = _db.Tickets.FirstOrDefault(t => t.Id == ticketId);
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
        _db.SaveChanges();
        return null;
    }

    public string? UpdateTicket(int ticketId, int? technicianId, TicketStatus status)
    {
        var ticket = _db.Tickets.FirstOrDefault(t => t.Id == ticketId);
        if (ticket is null) return "Ticket not found.";

        if (technicianId.HasValue && technicianId != ticket.TechnicianId)
        {
            var tech = _db.Users.FirstOrDefault(u => u.Id == technicianId.Value && u.Role == UserRole.Technician);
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

        _db.SaveChanges();
        return null;
    }

    public AppUser AddUser(AppUser user)
    {
        user.Id = 0;
        _db.Users.Add(user);
        _db.SaveChanges();
        return user;
    }

    public bool EmailExists(string email, int exceptUserId = 0)
    {
        var e = email.Trim().ToLower();
        return _db.Users.Any(u => u.Id != exceptUserId && u.Email.ToLower() == e);
    }

    public bool UpdateUser(AppUser updated)
    {
        var user = _db.Users.FirstOrDefault(u => u.Id == updated.Id);
        if (user is null) return false;

        user.FullName = updated.FullName.Trim();
        user.Email = updated.Email.Trim();
        user.Department = updated.Department.Trim();
        user.Role = updated.Role;
        user.IsActive = updated.IsActive;
        _db.SaveChanges();
        return true;
    }

    public PagedResult<Ticket> SearchTickets(string? search, TicketStatus? status,
     TicketPriority? priority, int page, int pageSize, int? requesterId = null)
    {
        IQueryable<Ticket> query = _db.Tickets.AsNoTracking()
            .Include(t => t.Requester)
            .Include(t => t.Technician);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            if (Codes.TryParseTicket(term, out var codeId))
                query = query.Where(t => t.Id == codeId);
            else
                query = query.Where(t =>
                    t.Subject.Contains(term) ||
                    t.Description.Contains(term) ||
                    (t.Requester != null && t.Requester.FullName.Contains(term)));
        }
        if (status.HasValue) query = query.Where(t => t.Status == status.Value);
        if (priority.HasValue) query = query.Where(t => t.Priority == priority.Value);

        if (requesterId.HasValue) query = query.Where(t => t.RequesterId == requesterId.Value);
        query = query.OrderByDescending(t => t.CreatedAt).ThenByDescending(t => t.Id);
        return PagedResult<Ticket>.From(query, page, pageSize);
    }

    public PagedResult<AppUser> SearchUsers(string? search, int page, int pageSize)
    {
        IQueryable<AppUser> query = _db.Users.AsNoTracking()
            .Include(u => u.RequestedTickets)
            .Include(u => u.AssignedTickets)
            .AsSplitQuery();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(u => u.FullName.Contains(term) ||
                                     u.Email.Contains(term) ||
                                     u.Department.Contains(term));
        }

        query = query.OrderBy(u => u.FullName).ThenBy(u => u.Id);
        return PagedResult<AppUser>.From(query, page, pageSize);
    }

    public PagedResult<AppUser> UsersWithOpenTickets(string? search, int page, int pageSize)
    {
        IQueryable<AppUser> query = _db.Users.AsNoTracking()
            .Include(u => u.RequestedTickets)
            .AsSplitQuery()
            .Where(u => u.RequestedTickets.Any(t =>
                t.Status == TicketStatus.Open || t.Status == TicketStatus.InProgress));

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(u => u.FullName.Contains(term) ||
                                     u.Email.Contains(term) ||
                                     u.Department.Contains(term));
        }

        query = query.OrderBy(u => u.FullName).ThenBy(u => u.Id);
        return PagedResult<AppUser>.From(query, page, pageSize);
    }
}