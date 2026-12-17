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
        var tickets = _store.Tickets;
        if (User.IsStaff())
        {
            var me = User.UserId(); 
            tickets = tickets.Where(t => t.RequesterId == me);
        }

        var vm = new DashboardViewModel
        {
            Open = tickets.Count(t => t.Status == TicketStatus.Open),
            InProgress = tickets.Count(t => t.Status == TicketStatus.InProgress),
            Resolved = tickets.Count(t => t.Status == TicketStatus.Done),
            Closed = tickets.Count(t => t.Status == TicketStatus.Closed),
            NeedsAttention = tickets
                .Where(t => t.Priority == TicketPriority.High && t.Status != TicketStatus.Closed)
                .OrderByDescending(t => t.CreatedAt)
                .Take(8)
                .ToList(),
            Recent = tickets
                .OrderByDescending(t => t.CreatedAt)
                .Take(6)
                .ToList()
        };

        return View(vm);
    }
}