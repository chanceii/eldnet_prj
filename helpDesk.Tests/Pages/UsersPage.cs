namespace helpDesk.Tests.Pages;

public class UsersPage : BasePage
{
    public UsersPage(IPage page) : base(page) { }

    public Task OpenAsync() => Page.GotoAsync("/Users");

    public ILocator EditLinks => Page.GetByRole(AriaRole.Link, new() { NameRegex = new Regex("edit", RegexOptions.IgnoreCase) });
    public ILocator AssistanceView => Page.GetByRole(AriaRole.Link, new() { NameRegex = new Regex("assist|open tickets", RegexOptions.IgnoreCase) });
    public ILocator ActiveTicketsCellFor(string text) => RowFor(text).Locator("td").Nth(4);


    public async Task SearchAsync(string term)
    {
        await OpenAsync();
        await Page.GetByPlaceholder("Search users").FillAsync(term);
        await Page.GetByRole(AriaRole.Button, new() { Name = "Search" }).ClickAsync();
    }
    public async Task SearchHereAsync(string term)
    {
        await Page.GetByPlaceholder("Search users").FillAsync(term);
        await Page.GetByRole(AriaRole.Button, new() { Name = "Search" }).ClickAsync();
    }
    public ILocator RowFor(string text) =>
        Page.GetByRole(AriaRole.Row).Filter(new() { HasText = text });

    public Task ClickEditAsync(string text) =>
    RowFor(text).GetByRole(AriaRole.Link, new() { Name = "Edit" }).ClickAsync();

    public async Task OpenAssistanceViewAsync()
    {
        await OpenAsync();
        await AssistanceView.ClickAsync();
    }
}