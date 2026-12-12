using helpDesk.Models;

namespace helpDesk.ViewModels
{
    public class TicketListViewModel
    {
        public string? Search { get; set; }
        public TicketStatus? Status { get; set; }
        public TicketPriority? Priority { get; set; }
        public PagedResult<Ticket> Paging { get; set; } = null!;
        public List<Ticket> Tickets => Paging.Items;
    }
}
