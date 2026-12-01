using helpDesk.Models;

namespace helpDesk.ViewModels;

public class DashboardViewModel
{
    public int Open { get; set; }
    public int InProgress { get; set; }
    public int Resolved { get; set; }
    public int Closed { get; set; }
    public List<Ticket> NeedsAttention { get; set; } = new();
}

public class TicketListViewModel
{
    public string? Search { get; set; }
    public TicketStatus? Status { get; set; }
    public TicketPriority? Priority { get; set; }
    public List<Ticket> Tickets { get; set; } = new();
}