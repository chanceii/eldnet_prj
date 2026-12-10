namespace helpDesk.Tests.Features;

[TestFixture]
public class TechnicianAssignmentTests : BaseTest
{
    [Test]
    public async Task TC11_AssignOpenTicket_ActiveTechnician()
    {
        var tech = await CreateTechnicianAsync();
        var id = await CreateTicketAsync(TestData.Unique("Assign"));

        await TicketDetails.AssignAsync(id, tech);

        await Expect(Page).ToHaveURLAsync(new Regex($@"/Tickets/Details/{id}$"));
        await Expect(TicketDetails.AssignedTechnician).ToHaveTextAsync(tech);
    }

    [Test]
    public async Task TC12_AssignInactiveTechnician()
    {
        var inactive = await CreateTechnicianAsync(active: false);
        var id = await CreateTicketAsync(TestData.Unique("Inactive"));

        await TicketDetails.AssignByNameAsync(id, inactive);

        await Expect(TicketDetails.ErrorMessage).ToContainTextAsync("inactive");
        await TicketDetails.OpenAsync(id);
        await Expect(TicketDetails.AssignedTechnician).ToHaveTextAsync("Unassigned");
    }

    [Test]
    public async Task TC13_AssignedTechnician_DisplayedOnTicket()
    {
        var tech = await CreateTechnicianAsync();
        var subject = TestData.Unique("Display");
        var id = await CreateTicketAsync(subject);
        await TicketDetails.AssignAsync(id, tech);

        await TicketDetails.OpenAsync(id);
        await Expect(TicketDetails.AssignedTechnician).ToHaveTextAsync(tech);

        await TicketList.OpenAsync();
        await Expect(TicketList.RowFor(subject)).ToContainTextAsync(tech);
    }

    [Test]
    public async Task TC14_ReassignTicket_ReplacesPreviousTechnician()
    {
        var techA = await CreateTechnicianAsync();
        var techB = await CreateTechnicianAsync();
        var subject = TestData.Unique("Reassign");
        var id = await CreateTicketAsync(subject);

        await TicketDetails.AssignAsync(id, techA);
        await TicketDetails.AssignAsync(id, techB);

        await Expect(TicketDetails.AssignedTechnician).ToHaveTextAsync(techB);
        await TicketList.OpenAsync();
        await Expect(TicketList.RowFor(subject)).ToContainTextAsync(techB);
        await Expect(TicketList.RowFor(subject)).Not.ToContainTextAsync(techA);
    }

    [Test]
    public async Task TC15_AssignNonexistentTechnician_TicketUnchanged()
    {
        var tech = await CreateTechnicianAsync();
        var id = await CreateTicketAsync(TestData.Unique("Nonexistent"));
        await TicketDetails.AssignAsync(id, tech);

        await TicketDetails.TamperTechnicianIdAsync("999");
        await TicketDetails.OpenAsync(id);
        await TicketDetails.ClickUpdateAsync();
        await Expect(TicketDetails.ErrorMessage).ToContainTextAsync("does not exist");

        await TicketDetails.OpenAsync(id);
        await Expect(TicketDetails.AssignedTechnician).ToHaveTextAsync(tech);
    }
}