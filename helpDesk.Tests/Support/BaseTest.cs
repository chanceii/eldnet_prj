using Microsoft.Playwright.NUnit;

namespace helpDesk.Tests.Support;

public abstract class BaseTest : PageTest
{
    protected UsersPage UsersList = null!;
    protected UserFormPage UserForm = null!;
    protected TicketsPage TicketList = null!;
    protected TicketFormPage TicketForm = null!;
    protected TicketDetailsPage TicketDetails = null!;

    public override BrowserNewContextOptions ContextOptions() => new()
    {
        BaseURL = "https://localhost:7138",
        IgnoreHTTPSErrors = true
    };

    protected SignInPage SignIn = null!;

    [SetUp]
    public async Task InitPages()
    {
        UsersList = new UsersPage(Page);
        UserForm = new UserFormPage(Page);
        TicketList = new TicketsPage(Page);
        TicketForm = new TicketFormPage(Page);
        TicketDetails = new TicketDetailsPage(Page);
        SignIn = new SignInPage(Page);

        await SignIn.SignInAsync("admin@helpdesk.test");
        await Expect(Page).Not.ToHaveURLAsync(new Regex("/Account/SignIn"));
    }

    // Arrange helpers: create the data a test needs
    protected async Task<string> CreateRequesterAsync()
    {
        var name = TestData.Unique("Req");
        await UserForm.CreateAsync(name, name + "@company.test", "IT");
        return name;
    }

    protected async Task<string> CreateTechnicianAsync(bool active = true)
    {
        var name = TestData.Unique("Tech");
        await UserForm.CreateAsync(name, name + "@company.test", "IT", "Technician", active);
        return name;
    }

    // Returns the new ticket's ID
    protected async Task<string> CreateTicketAsync(string subject, string category = "Software",
     string priority = "Medium", string? requester = null)
    {
        requester ??= await CreateRequesterAsync();
        await TicketForm.CreateAsync(subject, requester, "Test issue", category, priority);
        await Expect(Page).ToHaveURLAsync(new Regex(@"/Tickets/Details/\d+"));
        return TicketDetails.CurrentId;
    }

    protected async Task CloseTicketAsync(string id)
    {
        await TicketDetails.SetStatusAsync(id, "In Progress");
        await TicketDetails.SaveResolutionAsync("Resolved for test setup.");
        await TicketDetails.SetStatusAsync(id, "Closed");
    }
}