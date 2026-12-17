using helpDesk.Models;

namespace helpDesk.Data;

public static class DbSeeder
{
    public static void Seed(HelpDeskDbContext db)
    {
        Add("Maria Santos", "admin@helpdesk.test", "IT", UserRole.Admin);
        Add("Jose Reyes", "jose@helpdesk.test", "IT", UserRole.Technician);
        Add("Ana Cruz", "ana@helpdesk.test", "IT", UserRole.Technician);
        Add("Liza Bautista", "liza@helpdesk.test", "HR", UserRole.Staff);
        Add("Ramon Garcia", "ramon@helpdesk.test", "Finance", UserRole.Staff);
        db.SaveChanges();

        void Add(string name, string email, string department, UserRole role)
        {
            if (db.Users.Any(u => u.Email == email)) return;
            db.Users.Add(new AppUser { FullName = name, Email = email, Department = department, Role = role });
        }
    }
}