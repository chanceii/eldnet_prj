using helpDesk.Data;
using helpDesk.Models;
using helpDesk.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace HelpDesk.Controllers;

public class HomeController : Controller
{
    private readonly HelpDeskStore _store;

    public HomeController(HelpDeskStore store)
    {
        _store = store;
    }

    public IActionResult Index()
    {
        var vm = new DashboardViewModel
        {
            Open = _store.Tickets.Count(t => t.Status == TicketStatus.Open),
            InProgress = _store.Tickets.Count(t => t.Status == TicketStatus.InProgress),
            Resolved = _store.Tickets.Count(t => t.Status == TicketStatus.Done),
            Closed = _store.Tickets.Count(t => t.Status == TicketStatus.Closed),
            NeedsAttention = _store.Tickets
                .Where(t => t.Priority == TicketPriority.High && t.Status != TicketStatus.Closed)
                .OrderByDescending(t => t.CreatedAt)
                .Take(8)
                .ToList(),
            Recent = _store.Tickets
                .OrderByDescending(t => t.CreatedAt)
                .Take(6)
                .ToList()
        };

        return View(vm);
    }
}