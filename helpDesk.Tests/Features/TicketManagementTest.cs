namespace helpDesk.Tests.Features;

[TestFixture]
public class TicketManagementTests : BaseTest
{
    private async Task AssertRejectedAsync(string subject)
    {
        await Expect(TicketForm.Heading).ToBeVisibleAsync();
        await Expect(TicketForm.SubjectInput).ToHaveValueAsync(subject);
        await TicketList.OpenAsync();
        await Expect(TicketList.LinkFor(subject)).ToHaveCountAsync(0);
    }

    [Test]
    public async Task TC06_SubmitTicket_ValidData()
    {
        var requester = await CreateRequesterAsync();
        var subject = TestData.Unique("Laptop");

        await TicketForm.CreateAsync(subject, requester, "Laptop does not power on.", "Hardware", "High");

        await Expect(Page).ToHaveURLAsync(new Regex(@"/Tickets/Details/\d+"));
        await Expect(TicketDetails.Heading).ToContainTextAsync(subject);
        await Expect(Page.GetByText("Laptop does not power on.")).ToBeVisibleAsync();
        await Expect(TicketDetails.Details).ToContainTextAsync("Hardware");
        await Expect(TicketDetails.PriorityTag).ToHaveTextAsync("High");
    }

    [Test]
    public async Task TC07_SubmitTicket_MissingCategory()
    {
        var requester = await CreateRequesterAsync();
        var subject = TestData.Unique("NoCategory");

        await TicketForm.CreateAsync(subject, requester, "Laptop does not power on.",
            priority: "High", rawCategory: "");

        await AssertRejectedAsync(subject);
    }

    [TestCase("Urgent-Plus")]
    [TestCase("99")]
    public async Task TC08_SubmitTicket_UndefinedPriority(string badPriority)
    {
        var requester = await CreateRequesterAsync();
        var subject = TestData.Unique("BadPriority");

        await TicketForm.CreateAsync(subject, requester, "Email not syncing.", rawPriority: badPriority);

        await AssertRejectedAsync(subject);
    }

    [Test]
    public async Task TC09_NewTickets_UniqueIdAndOpenStatus()
    {
        var idA = await CreateTicketAsync(TestData.Unique("TicketA"), priority: "Low");
        await Expect(TicketDetails.StatusTag).ToHaveTextAsync("Open");

        var idB = await CreateTicketAsync(TestData.Unique("TicketB"), priority: "Low");

        Assert.That(idB, Is.Not.EqualTo(idA));
    }

    [Test]
    public async Task TC10_SubmitTicket_EmptyDescription()
    {
        var requester = await CreateRequesterAsync();
        var subject = TestData.Unique("NoDescription");

        await TicketForm.CreateAsync(subject, requester, "", priority: "Low");

        await Expect(TicketForm.DescriptionError).ToContainTextAsync("required");
        await AssertRejectedAsync(subject);
    }
}