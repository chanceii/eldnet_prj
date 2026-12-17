using System.Text;

namespace helpDesk.Tests.Pages;

public class TicketFormPage : BasePage
{
    public TicketFormPage(IPage page) : base(page) { }

    public ILocator Heading => Page.GetByRole(AriaRole.Heading, new() { Name = "New ticket" });
    public ILocator SubjectInput => Page.GetByLabel("Subject");
    public ILocator DescriptionError => Page.Locator("span[data-valmsg-for='Description']");

    public Task OpenAsync() => Page.GotoAsync("/Tickets/Create");

    // rawCategory / rawPriority simulate a tampered request (values the dropdown doesn't offer)
    public async Task CreateAsync(string subject, string ? requester, string description,
        string category = "Software", string priority = "Medium",
        string? rawCategory = null, string? rawPriority = null)
    {
        await OpenAsync();
        await SubjectInput.FillAsync(subject);
        await Page.GetByLabel("Category").SelectOptionAsync(new SelectOptionValue { Label = category });
        await Page.GetByLabel("Priority").SelectOptionAsync(new SelectOptionValue { Label = priority });
        if (requester != null)
            await Page.GetByLabel("Requested by").SelectOptionAsync(new SelectOptionValue { Label = requester });
        if (!string.IsNullOrEmpty(description))
            await Page.GetByLabel("What is happening?").FillAsync(description);

        if (rawCategory != null || rawPriority != null)
            await TamperAsync(rawCategory, rawPriority);

        await Page.GetByRole(AriaRole.Button, new() { Name = "Submit ticket" }).ClickAsync();
    }

    private async Task TamperAsync(string? category, string? priority)
    {
        await Page.RouteAsync("**/Tickets/Create", async route =>
        {
            if (route.Request.Method != "POST") { await route.ContinueAsync(); return; }
            var body = route.Request.PostData ?? "";
            if (category != null)
                body = Regex.Replace(body, "(^|&)Category=[^&]*", "$1Category=" + Uri.EscapeDataString(category));
            if (priority != null)
                body = Regex.Replace(body, "(^|&)Priority=[^&]*", "$1Priority=" + Uri.EscapeDataString(priority));
            await route.ContinueAsync(new() { PostData = Encoding.UTF8.GetBytes(body) });
        });
    }
}