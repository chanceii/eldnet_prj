using Microsoft.Playwright;

namespace helpDesk.Tests;

public static class Helpers
{
    public static string Unique(string prefix) => $"{prefix}{DateTime.Now.Ticks}";
    public static async Task SetRawOptionAsync(this IPage page, string label, string value)
    {
        await page.GetByLabel(label).EvaluateAsync
            ("(el, v => {const o = document.createElement('option'); o.value = v; o.text = v || '(blank)'; el.add(o); el.value = v;}",
            value);
    }
    public static async Task CreateTicketAsync(this IPage page, string subject, string requester,
        string description, string category = "Software", string priority = "Medium",
            string? rawCategory = null, string? rawPriority = null)
    {
        await page.GotoAsync("/Tickets/Create");
        await page.GetByLabel("Subject").FillAsync(subject);

        if (rawCategory != null) await page.SetRawOptionAsync("Category", rawCategory);
        else await page.GetByLabel("Category").SelectOptionAsync(new SelectOptionValue { Label = category });

        if (rawPriority != null) await page.SetRawOptionAsync("Priority", rawPriority);
        else await page.GetByLabel("Priority").SelectOptionAsync(new SelectOptionValue { Label = priority });

        await page.GetByLabel("Requested by").SelectOptionAsync(new SelectOptionValue { Label = requester });

        if (!string.IsNullOrEmpty(description))
            await page.GetByLabel("What is happening?").FillAsync(description);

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
}