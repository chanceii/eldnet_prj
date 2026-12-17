using helpDesk.Data;
using helpDesk.Models;
using helpDesk.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace helpDesk.Controllers;

public class TicketsController : Controller
{
    private readonly HelpDeskStore _store;

    public TicketsController(HelpDeskStore store)
    {
        _store = store;
    }

    public IActionResult Index(string? search, TicketStatus? status, TicketPriority? priority, int page = 1)
    {
        int? onlyMine = User.IsStaff() ? User.UserId() : null;
        var vm = new TicketListViewModel
        {
            Search = search,
            Status = status,
            Priority = priority,
            Paging = _store.SearchTickets(search, status, priority, page, PagedResult.DefaultPageSize, onlyMine)
        };
        return View(vm);
    }

    public IActionResult Create()
    {
        PopulateRequesters();
        var requesterId = User.IsStaff() ? User.UserId() : _store.Users.FirstOrDefault()?.Id ?? 1;
        return View(new Ticket { RequesterId = requesterId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Ticket ticket)
    {
        if (User.IsStaff()) ticket.RequesterId = User.UserId();

        // Ignore fields the form doesn't offer, in case the request was tampered with
        ticket.Status = TicketStatus.Open;
        ticket.TechnicianId = null;
        ticket.Technician = null;
        ticket.Requester = null;
        ticket.Resolution = null;
        ticket.ResolvedAt = null;
        ticket.Comments = new();
        ticket.History = new();

        if (!ModelState.IsValid)
        {
            PopulateRequesters();
            return View(ticket);
        }

        var created = _store.AddTicket(ticket);
        return RedirectToAction(nameof(Details), new { id = created.Id });
    }

    public IActionResult Details(int id)
    {
        var ticket = Visible(id);
        if (ticket is null) return NotFound();

        ViewBag.Technicians = _store.Users.Where(u => u.Role == UserRole.Technician).ToList();
        return View(ticket);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult AddComment(int id, string? text)
    {
        var ticket = Visible(id);
        if (ticket is null) return NotFound();
        if (!User.IsStaff() && !User.CanWork(ticket)) return Forbid();

        _store.AddComment(id, text ?? string.Empty, User.UserId());
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult SaveResolution(int id, string? resolution)
    {
        var ticket = Visible(id);
        if (ticket is null) return NotFound();
        if (!User.CanWork(ticket)) return Forbid();

        var error = _store.SaveResolution(id, resolution);
        if (error != null) TempData["Error"] = error;
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Update(int id, int? technicianId, TicketStatus status)
    {
        var ticket = Visible(id);
        if (ticket is null) return NotFound();
        if (!User.CanWork(ticket)) return Forbid();
        if (!User.IsAdmin()) technicianId = ticket.TechnicianId;

        var error = _store.UpdateTicket(id, technicianId, status);
        if (error != null) TempData["Error"] = error;
        return RedirectToAction(nameof(Details), new { id });
    }

    private Ticket? Visible(int id)
    {
        var ticket = _store.Tickets.FirstOrDefault(t => t.Id == id);
        return ticket is not null && User.CanSee(ticket) ? ticket : null;
    }

    private void PopulateRequesters()
    {
        ViewBag.Requesters = new SelectList(_store.Users, nameof(AppUser.Id), nameof(AppUser.FullName));
    }
}