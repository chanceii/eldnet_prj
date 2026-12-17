using helpDesk.Models;
using helpDesk.ViewModels;
using Microsoft.EntityFrameworkCore;
namespace helpDesk.Data;

public class RequestStore
{
    private readonly HelpDeskDbContext _db;
    public RequestStore(HelpDeskDbContext db) => _db = db;

    public int PendingCount() => _db.Requests.Count(r => r.Status == RequestStatus.Pending);

    public bool HasPending(string email) =>
        _db.Requests.Any(r => r.Email == email && r.Status == RequestStatus.Pending);

    public TicketRequest? Find(int id) =>
        _db.Requests.Include(r => r.Ticket).FirstOrDefault(r => r.Id == id);

    public PagedResult<TicketRequest> List(int page) => PagedResult<TicketRequest>.From(
        _db.Requests.AsNoTracking().OrderBy(r => r.Status).ThenByDescending(r => r.Id),
        page, PagedResult.DefaultPageSize);

    public TicketRequest Add(RequestForm f)
    {
        var r = new TicketRequest
        {
            Name = f.Name.Trim(),
            Email = f.Email.Trim(),
            Department = f.Department.Trim(),
            Category = f.Category,
            Subject = f.Subject.Trim(),
            Description = f.Description.Trim(),
            CreatedAt = DateTime.UtcNow
        };
        _db.Requests.Add(r);
        _db.SaveChanges();
        return r;
    }

    public string? Convert(int id, TicketPriority priority, int staffId)
    {
        var r = Find(id);
        if (r is null || r.Status != RequestStatus.Pending) return "This request is no longer pending.";

        var contact = _db.Users.FirstOrDefault(u => u.Email == r.Email)
            ?? new AppUser { FullName = r.Name, Email = r.Email, Department = r.Department, Role = UserRole.Guest };

        r.Ticket = new Ticket
        {
            Subject = r.Subject,
            Description = r.Description,
            Category = r.Category,
            Priority = priority,
            Requester = contact,
            CreatedAt = DateTime.UtcNow
        };
        Close(r, RequestStatus.Converted, staffId);
        return null;
    }

    public string? Reject(int id, string? reason, int staffId)
    {
        var r = Find(id);
        if (r is null || r.Status != RequestStatus.Pending) return "This request is no longer pending.";
        if (string.IsNullOrWhiteSpace(reason) || reason.Length > 500)
            return "Enter a reason of up to 500 characters.";

        r.RejectReason = reason.Trim();
        Close(r, RequestStatus.Rejected, staffId);
        return null;
    }

    private void Close(TicketRequest r, RequestStatus status, int staffId)
    {
        r.Status = status;
        r.ProcessedAt = DateTime.UtcNow;
        r.ProcessedById = staffId;
        _db.SaveChanges();
    }
}