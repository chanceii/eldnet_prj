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
        _store.HydrateNavigation();
    }

    public IActionResult Index(string? search, TicketStatus? status, TicketPriority? priority)
    {
        var query = _store.Tickets.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(t =>
                t.Subject.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                t.Description.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                (t.Requester?.FullName.Contains(term, StringComparison.OrdinalIgnoreCase) ?? false));
        }

        if (status.HasValue)
            query = query.Where(t => t.Status == status.Value);

        if (priority.HasValue)
            query = query.Where(t => t.Priority == priority.Value);

        var vm = new TicketListViewModel
        {
            Search = search,
            Status = status,
            Priority = priority,
            Tickets = query.OrderByDescending(t => t.CreatedAt).ToList()
        };

        return View(vm);
    }

    public IActionResult Create()
    {
        PopulateRequesters();
        return View(new Ticket { RequesterId = _store.Users.FirstOrDefault()?.Id ?? 1 });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Ticket ticket)
    {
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
        var ticket = _store.Tickets.FirstOrDefault(t => t.Id == id);
        if (ticket is null) return NotFound();

        ViewBag.Technicians = _store.Users.Where(u => u.Role == UserRole.Technician).ToList();
        return View(ticket);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult AddComment(int id, string? text)
    {
        _store.AddComment(id, text ?? string.Empty);
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult SaveResolution(int id, string? resolution)
    {
        var error = _store.SaveResolution(id, resolution);
        if (error != null) TempData["Error"] = error;
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Update(int id, int? technicianId, TicketStatus status)
    {
        var error = _store.UpdateTicket(id, technicianId, status);
        if (error != null) TempData["Error"] = error;
        return RedirectToAction(nameof(Details), new { id });
    }

    private void PopulateRequesters()
    {
        ViewBag.Requesters = new SelectList(_store.Users, nameof(AppUser.Id), nameof(AppUser.FullName));
    }
}