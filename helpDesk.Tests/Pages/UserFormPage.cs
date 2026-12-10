namespace helpDesk.Tests.Pages;

public class UserFormPage : BasePage
{
    public UserFormPage(IPage page) : base(page) { }

    public ILocator EmailError => Page.Locator("span[data-valmsg-for='Email']");

    public Task OpenAsync() => Page.GotoAsync("/Users/Create");
    public ILocator ActiveControl => Page.GetByLabel("Active");
    public async Task CreateAsync
        (string name, string email, 
        string department, string role = "Employee", bool active = true)
    {
        await OpenAsync();
        await Page.GetByLabel("Full name").FillAsync(name);
        if (!string.IsNullOrEmpty(email))
            await Page.GetByLabel("Email", new() { Exact = true }).FillAsync(email);
        await Page.GetByLabel("Department").FillAsync(department);
        await Page.GetByLabel("Role").SelectOptionAsync(role);
        if (!active) await Page.GetByLabel("Active", new() { Exact = true }).UncheckAsync();
        await Page.GetByRole(AriaRole.Button, new() { Name = "Save user" }).ClickAsync();
    }

    public async Task ChangeDepartmentAsync(string department)
    {
        await Page.GetByLabel("Department").FillAsync(department);
        await Page.GetByRole(AriaRole.Button, new() { Name = "Save changes" }).ClickAsync();
    }
}