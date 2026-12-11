namespace helpDesk.Models
{
    public class StatusChange
    {
        public int TicketId { get; set; }
        public int Id { get; set; }
        public TicketStatus From { get; set; }
        public TicketStatus To { get; set; }
        public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
    }
}
