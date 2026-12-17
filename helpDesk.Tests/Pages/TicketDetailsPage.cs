using System.Text;

namespace helpDesk.Tests.Pages;

public class TicketDetailsPage : BasePage
{
    public TicketDetailsPage(IPage page) : base(page) { }

    public string CurrentId => Regex.Match(Page.Url, @"/Tickets/Details/(\d+)").Groups[1].Value;

    public ILocator Heading => Page.Locator("#app-main h1");
    public ILocator StatusTag => Page.Locator("span.tag[class*=' s-']");
    public ILocator PriorityTag => Page.Locator("span.tag[class*=' p-']");
    public ILocator Details => Page.Locator("dl");
    public ILocator AssignedTechnician => Page.Locator("#technicianId option:checked");
    public ILocator LogItems => Page.Locator("ul.log li");
    public ILocator ResolutionBox => Page.Locator("#resolution");
    public ILocator HistoryText => Page.GetByText(new Regex("history", RegexOptions.IgnoreCase));
    public ILocator DeleteButtons => Page.GetByRole(AriaRole.Button, new() { NameRegex = new Regex("delete", RegexOptions.IgnoreCase) });
    public ILocator ErrorMessage => Page.Locator("#form-error");
    public ILocator HistoryItems => Page.Locator("ul.history li");
    public Task OpenAsync(string id) => Page.GotoAsync($"/Tickets/Details/{id}");


    public async Task AssignAsync(string id, string technician)
    {
        await OpenAsync(id);
        await Page.GetByLabel("Assigned technician").SelectOptionAsync(new SelectOptionValue { Label = technician });
        await Page.GetByRole(AriaRole.Button, new() { Name = "Update ticket" }).ClickAsync();
    }

    public async Task AssignByNameAsync(string id, string technicianName)
    {
        await OpenAsync(id);
        var value = await Page.Locator("#technicianId option", new() { HasText = technicianName })
            .GetAttributeAsync("value");
        await Page.Locator("#technicianId").SelectOptionAsync(value!);
        await ClickUpdateAsync();
    }

    public async Task SetStatusAsync(string id, string status)
    {
        await OpenAsync(id);
        await Page.GetByLabel("Status", new() { Exact = true }).SelectOptionAsync(new SelectOptionValue { Label = status });
        await Page.GetByRole(AriaRole.Button, new() { Name = "Update ticket" }).ClickAsync();
    }

    public async Task AddStepAsync(string text)
    {
        await Page.Locator("#text").FillAsync(text);
        await Page.GetByRole(AriaRole.Button, new() { Name = "Add step" }).ClickAsync();
    }

    public async Task SaveResolutionAsync(string text)
    {
        await ResolutionBox.FillAsync(text);
        await Page.GetByRole(AriaRole.Button, new() { Name = "Save resolution" }).ClickAsync();
    }

    // Simulates a tampered request: the next Update POST carries technicianId = the given value
    public async Task TamperTechnicianIdAsync(string technicianId)
    {
        await Page.RouteAsync("**/Tickets/Update/*", async route =>
        {
            if (route.Request.Method != "POST") { await route.ContinueAsync(); return; }
            var body = Regex.Replace(route.Request.PostData ?? "",
                "(^|&)technicianId=[^&]*", "$1technicianId=" + technicianId);
            await route.ContinueAsync(new() { PostData = Encoding.UTF8.GetBytes(body) });
        });
    }

    public Task ClickUpdateAsync() =>
        Page.GetByRole(AriaRole.Button, new() { Name = "Update ticket" }).ClickAsync();
}