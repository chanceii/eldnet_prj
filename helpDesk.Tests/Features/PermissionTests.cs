namespace helpDesk.Tests.Features;

public class PermissionTests : BaseTest
{
    private async Task SwitchToAsync(string email)
    {
        await SignIn.SignInAsync(email);
        await Expect(Page).Not.ToHaveURLAsync(new Regex("/Account/SignIn"));
    }

    [Test]
    public async Task Staff_CannotOpenUsersPage()
    {
        await SwitchToAsync("liza@helpdesk.test");
        await Page.GotoAsync("/Users");
        await Expect(Page.GetByTestId("no-access")).ToBeVisibleAsync();
    }

    [Test]
    public async Task Staff_GetsNotFound_ForOthersTicket()
    {
        var id = await CreateTicketAsync(TestData.Unique("Private"));
        await SwitchToAsync("liza@helpdesk.test");
        var response = await Context.APIRequest.GetAsync($"/Tickets/Details/{id}");
        Assert.That(response.Status, Is.EqualTo(404));
    }

    [Test]
    public async Task Staff_CreatesTicketForThemselves()
    {
        await SwitchToAsync("liza@helpdesk.test");
        await TicketForm.CreateAsync(TestData.Unique("Mine"), null, "Test issue");
        await Expect(TicketDetails.Details).ToContainTextAsync("Liza Bautista");
    }

    [Test]
    public async Task Technician_CannotUpdateUnassignedTicket()
    {
        var id = await CreateTicketAsync(TestData.Unique("Unassigned"));
        await SwitchToAsync("jose@helpdesk.test");
        await TicketDetails.OpenAsync(id);
        await Expect(Page.GetByRole(AriaRole.Button, new() { Name = "Update ticket" })).ToHaveCountAsync(0);
    }
}