using helpDesk.Models;
using Microsoft.EntityFrameworkCore;

namespace helpDesk.Data;

public class HelpDeskDbContext : DbContext
{
    public HelpDeskDbContext(DbContextOptions<HelpDeskDbContext> options) : base(options) { }

    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<Ticket> Tickets => Set<Ticket>();
    public DbSet<TicketComment> Comments => Set<TicketComment>();
    public DbSet<StatusChange> StatusChanges => Set<StatusChange>();
    public DbSet<TicketRequest> Requests => Set<TicketRequest>();
    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<AppUser>(e =>
        {
            e.HasIndex(u => u.Email).IsUnique();
            e.HasMany(u => u.RequestedTickets).WithOne(t => t.Requester)
                .HasForeignKey(t => t.RequesterId).OnDelete(DeleteBehavior.Restrict);
            e.HasMany(u => u.AssignedTickets).WithOne(t => t.Technician)
                .HasForeignKey(t => t.TechnicianId).OnDelete(DeleteBehavior.Restrict);
        });

        b.Entity<Ticket>(e =>
        {
            e.HasMany(t => t.Comments).WithOne(c => c.Ticket)
                .HasForeignKey(c => c.TicketId).OnDelete(DeleteBehavior.Cascade);
            e.HasMany(t => t.History).WithOne()
                .HasForeignKey(s => s.TicketId).OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<TicketComment>()
            .HasOne(c => c.Author).WithMany()
            .HasForeignKey(c => c.AuthorId).OnDelete(DeleteBehavior.SetNull);
    }
}