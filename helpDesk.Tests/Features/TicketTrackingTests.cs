namespace helpDesk.Tests.Features;

[TestFixture]
public class TicketTrackingTests : BaseTest
{
    [Test]
    public async Task TC16_DisplayCurrentStatus()
    {
        var subjects = new Dictionary<string, string>();
        foreach (var status in new[] { "Open", "In Progress", "Resolved", "Closed" })
        {
            var subject = TestData.Unique("Status");
            var id = await CreateTicketAsync(subject);
            switch (status)
            {
                case "In Progress":
                    await TicketDetails.SetStatusAsync(id, "In Progress");
                    break;
                case "Resolved":
                    await TicketDetails.SetStatusAsync(id, "In Progress");
                    await TicketDetails.SaveResolutionAsync("Fixed for test.");
                    break;
                case "Closed":
                    await CloseTicketAsync(id);
                    break;
            }
            subjects[status] = subject;
        }

        await TicketList.OpenAsync();
        foreach (var (status, subject) in subjects)
            await Expect(TicketList.StatusCellFor(subject)).ToHaveTextAsync(status);
    }
    [Test]
    public async Task TC17_OpenToInProgress()
    {
        var subject = TestData.Unique("Progress");
        var id = await CreateTicketAsync(subject);

        await TicketDetails.SetStatusAsync(id, "In Progress");

        await Expect(TicketDetails.StatusTag).ToHaveTextAsync("In Progress");
        await TicketList.OpenAsync();
        await Expect(TicketList.StatusCellFor(subject)).ToHaveTextAsync("In Progress");
    }

    [Test]
    public async Task TC18_OpenToClosed_Rejected()
    {
        var id = await CreateTicketAsync(TestData.Unique("DirectClose"));

        await TicketDetails.SetStatusAsync(id, "Closed");

        await Expect(TicketDetails.ErrorMessage).ToContainTextAsync("directly");
        await TicketDetails.OpenAsync(id);
        await Expect(TicketDetails.StatusTag).ToHaveTextAsync("Open");
    }

    [Test]
    public async Task TC19_FilterByStatus()
    {
        var openSubject = TestData.Unique("StillOpen");
        var progSubject = TestData.Unique("InProg");
        await CreateTicketAsync(openSubject);
        var id = await CreateTicketAsync(progSubject);
        await TicketDetails.SetStatusAsync(id, "In Progress");

        await TicketList.OpenAsync();
        await TicketList.FilterByStatusAsync("In Progress");

        await Expect(TicketList.LinkFor(progSubject)).ToBeVisibleAsync();
        await Expect(TicketList.LinkFor(openSubject)).ToHaveCountAsync(0);
        var statuses = await TicketList.StatusColumnAsync();
        Assert.That(statuses, Is.Not.Empty);
        Assert.That(statuses.Select(s => s.Trim()), Is.All.EqualTo("In Progress"));
    }

    [Test]
    public async Task TC20_StatusChange_DateTimeRecorded()
    {
        var id = await CreateTicketAsync(TestData.Unique("History"));
        await TicketDetails.SetStatusAsync(id, "In Progress");

        await TicketDetails.OpenAsync(id);

        await Expect(TicketDetails.HistoryItems).ToHaveCountAsync(1);
        await Expect(TicketDetails.HistoryItems.First).ToContainTextAsync("In Progress");
        await Expect(TicketDetails.HistoryItems.First).ToContainTextAsync(new Regex(@"\d{1,2}:\d{2}"));
    }
}