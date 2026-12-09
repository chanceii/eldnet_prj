using helpDesk.Test;
using Microsoft.Playwright;
using System.Text;
using System.Text.RegularExpressions;

namespace helpDesk.Tests;

[TestFixture]
public class TechnicianAssignmentTests : BaseTest
{
    private async Task<string> NewTicketAsync(string subject)
    {
        var requester = Helpers.Unique("Req");
        await Page.CreateUserAsync(requester, requester + "@company.test", "IT");
        await Page.CreateTicketAsync(subject, requester, "Test issue", "Software", "Medium");
        return Page.TicketId();
    }

    private ILocator AssignedOption => Page.Locator("#technicianId option:checked");

    [Test]
    public async Task TC11_AssignOpenTicket_ActiveTechnician()
    {
        var tech = Helpers.Unique("Tech");
        await Page.CreateTechnicianAsync(tech);
        var id = await NewTicketAsync(Helpers.Unique("Assign"));

        await Page.AssignTechnicianAsync(id, tech);

        await Expect(Page).ToHaveURLAsync(new Regex($@"/Tickets/Details/{id}$"));
        await Expect(AssignedOption).ToHaveTextAsync(tech);
    }

    [Test]
    public async Task TC12_AssignInactiveTechnician()
    {
        // The Add user form has no way to mark a technician inactive.
        await Page.GotoAsync("/Users/Create");
        var activeControls = await Page.GetByLabel("Active").CountAsync();

        Assert.That(activeControls, Is.GreaterThan(0),
            "No Active/Inactive option exists for users, so an inactive technician cannot be created or rejected (FR-12 not implemented).");
    }

    [Test]
    public async Task TC13_AssignedTechnician_DisplayedOnTicket()
    {
        var tech = Helpers.Unique("Tech");
        var subject = Helpers.Unique("Display");
        await Page.CreateTechnicianAsync(tech);
        var id = await NewTicketAsync(subject);
        await Page.AssignTechnicianAsync(id, tech);

        await Page.GotoAsync($"/Tickets/Details/{id}");
        await Expect(AssignedOption).ToHaveTextAsync(tech);

        await Page.GotoAsync("/Tickets");
        var row = Page.GetByRole(AriaRole.Row).Filter(new() { HasText = subject });
        await Expect(row).ToContainTextAsync(tech);
    }

    [Test]
    public async Task TC14_ReassignTicket_ReplacesPreviousTechnician()
    {
        var techA = Helpers.Unique("TechA");
        var techB = Helpers.Unique("TechB");
        var subject = Helpers.Unique("Reassign");
        await Page.CreateTechnicianAsync(techA);
        await Page.CreateTechnicianAsync(techB);
        var id = await NewTicketAsync(subject);

        await Page.AssignTechnicianAsync(id, techA);
        await Page.AssignTechnicianAsync(id, techB);

        await Expect(AssignedOption).ToHaveTextAsync(techB);
        await Page.GotoAsync("/Tickets");
        var row = Page.GetByRole(AriaRole.Row).Filter(new() { HasText = subject });
        await Expect(row).ToContainTextAsync(techB);
        await Expect(row).Not.ToContainTextAsync(techA);
    }

    [Test]
    public async Task TC15_AssignNonexistentTechnician_TicketUnchanged()
    {
        var tech = Helpers.Unique("Tech");
        await Page.CreateTechnicianAsync(tech);
        var id = await NewTicketAsync(Helpers.Unique("Nonexistent"));
        await Page.AssignTechnicianAsync(id, tech);

        // Rewrite the next Update request so it carries technicianId=999
        await Page.RouteAsync("**/Tickets/Update/*", async route =>
        {
            if (route.Request.Method != "POST") { await route.ContinueAsync(); return; }
            var body = Regex.Replace(route.Request.PostData ?? "",
                "(^|&)technicianId=[^&]*", "$1technicianId=999");
            await route.ContinueAsync(new() { PostData = Encoding.UTF8.GetBytes(body) });
        });

        await Page.GotoAsync($"/Tickets/Details/{id}");
        await Page.GetByRole(AriaRole.Button, new() { Name = "Update ticket" }).ClickAsync();

        await Page.GotoAsync($"/Tickets/Details/{id}");
        await Expect(AssignedOption).ToHaveTextAsync(tech);
    }
}