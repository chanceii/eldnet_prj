using Microsoft.Playwright;
using System.Text;
using System.Text.RegularExpressions;

namespace helpDesk.Tests;

public static class Helpers
{
    public static string Unique(string prefix) => $"{prefix}{DateTime.Now.Ticks}";
    public static async Task CreateTicketAsync(this IPage page, string subject, string requester,
        string description, string category = "Software", string priority = "Medium",
        string? rawCategory = null, string? rawPriority = null)
    {
        await page.GotoAsync("/Tickets/Create");
        await page.GetByLabel("Subject").FillAsync(subject);
        await page.GetByLabel("Category").SelectOptionAsync(new SelectOptionValue { Label = category });
        await page.GetByLabel("Priority").SelectOptionAsync(new SelectOptionValue { Label = priority });
        await page.GetByLabel("Requested by").SelectOptionAsync(new SelectOptionValue { Label = requester });

        if (!string.IsNullOrEmpty(description))
            await page.GetByLabel("What is happening?").FillAsync(description);

        if (rawCategory != null || rawPriority != null)
        {
            await page.RouteAsync("**/Tickets/Create", async route =>
            {
                if (route.Request.Method != "POST") { await route.ContinueAsync(); return; }

                var body = route.Request.PostData ?? "";
                if (rawCategory != null)
                    body = Regex.Replace(body, "(^|&)Category=[^&]*",
                        "$1Category=" + Uri.EscapeDataString(rawCategory));
                if (rawPriority != null)
                    body = Regex.Replace(body, "(^|&)Priority=[^&]*",
                        "$1Priority=" + Uri.EscapeDataString(rawPriority));

                await route.ContinueAsync(new() { PostData = Encoding.UTF8.GetBytes(body) });
            });
        }

        await page.GetByRole(AriaRole.Button, new() { Name = "Submit ticket" }).ClickAsync();
    }

    public static async Task CreateUserAsync(this IPage page, string name, string email,
        string dept, string role = "Employee")
    {
        await page.GotoAsync("/Users/Create");
        await page.GetByLabel("Full name").FillAsync(name);
        if (!string.IsNullOrEmpty(email))
            await page.GetByLabel("Email", new() { Exact = true }).FillAsync(email);
        await page.GetByLabel("Department").FillAsync(dept);
        await page.GetByLabel("Role").SelectOptionAsync(role);
        await page.GetByRole(AriaRole.Button, new() { Name = "Save user" }).ClickAsync();
    }

    public static async Task SearchUsersAsync(this IPage page, string term)
    {
        await page.GotoAsync("/Users");
        await page.GetByPlaceholder("Search users").FillAsync(term);
        await page.GetByRole(AriaRole.Button, new() { Name = "Search" }).ClickAsync();
    }
    public static Task CreateTechnicianAsync(this IPage page, string name) =>
    page.CreateUserAsync(name, name + "@company.test", "IT", "Technician");

    public static string TicketId(this IPage page) =>
        Regex.Match(page.Url, @"/Tickets/Details/(\d+)").Groups[1].Value;

    public static async Task AssignTechnicianAsync(this IPage page, string ticketId, string technician)
    {
        await page.GotoAsync($"/Tickets/Details/{ticketId}");
        await page.GetByLabel("Assigned technician")
            .SelectOptionAsync(new SelectOptionValue { Label = technician });
        await page.GetByRole(AriaRole.Button, new() { Name = "Update ticket" }).ClickAsync();
    }
}