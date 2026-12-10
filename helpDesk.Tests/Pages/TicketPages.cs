namespace helpDesk.Tests.Pages;

public class TicketsPage : BasePage
{
    public TicketsPage(IPage page) : base(page) { }

    public Task OpenAsync() => Page.GotoAsync("/Tickets");

    public ILocator LinkFor(string subject) => Page.GetByRole(AriaRole.Link, new() { Name = subject });
    public ILocator RowFor(string subject) => Page.GetByRole(AriaRole.Row).Filter(new() { HasText = subject });
    public ILocator StatusCellFor(string subject) => RowFor(subject).Locator("td").Nth(5);

    public async Task FilterByStatusAsync(string status)
    {
        await Page.GetByLabel("Filter by status").SelectOptionAsync(new SelectOptionValue { Label = status });
        await Page.GetByRole(AriaRole.Button, new() { Name = "Apply filters" }).ClickAsync();
    }

    public Task<IReadOnlyList<string>> StatusColumnAsync() =>
        Page.Locator("tbody tr td:nth-child(6)").AllInnerTextsAsync();
}