using helpDesk.Models;

namespace helpDesk.ViewModels
{
    public class DashboardViewModel
    {
        public int Open { get; set; }
        public int InProgress { get; set; }
        public int Resolved { get; set; }
        public int Closed { get; set; }
        public List<Ticket> NeedsAttention { get; set; } = new();
        public List<Ticket> Recent { get; set; } = new();
    }
}
