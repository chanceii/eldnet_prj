using helpDesk.Models;

namespace helpDesk.ViewModels
{
    public class TicketListViewModel
    {
        public string? Search { get; set; }
        public TicketStatus? Status { get; set; }
        public TicketPriority? Priority { get; set; }
        public List<Ticket> Tickets { get; set; } = new();
    }
}
