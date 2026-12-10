namespace helpDesk.Tests.Features;

[TestFixture]
public class ResolutionRecordsTests : BaseTest
{
    private async Task<string> InProgressTicketAsync()
    {
        var id = await CreateTicketAsync(TestData.Unique("Resolution"));
        await TicketDetails.SetStatusAsync(id, "In Progress");
        return id;
    }

    [Test]
    public async Task TC21_RecordTroubleshootingSteps()
    {
        await InProgressTicketAsync();

        await TicketDetails.AddStepAsync("Restarted device; checked power adapter.");

        await Expect(TicketDetails.LogItems).ToContainTextAsync("Restarted device; checked power adapter.");
    }

    [Test]
    public async Task TC22_RecordResolution_MarksResolved()
    {
        await InProgressTicketAsync();                                                                                                                                                                                                      

        await TicketDetails.SaveResolutionAsync("Replaced faulty power adapter; device tested.");

        await Expect(TicketDetails.StatusTag).ToHaveTextAsync("Resolved");
        await Expect(TicketDetails.ResolutionBox).ToHaveValueAsync("Replaced faulty power adapter; device tested.");
    }

    [Test]
    public async Task TC23_BlankResolution_StatusUnchanged()
    {
        await InProgressTicketAsync();

        await TicketDetails.SaveResolutionAsync("");

        await Expect(TicketDetails.StatusTag).ToHaveTextAsync("In Progress");
    }

    [Test]
    public async Task TC23b_ResolvedViaDropdown_WithoutResolution_Rejected()
    {
        var id = await InProgressTicketAsync();

        await TicketDetails.SetStatusAsync(id, "Resolved");

        await TicketDetails.OpenAsync(id);
        await Expect(TicketDetails.StatusTag).ToHaveTextAsync("In Progress");
    }                   
                                                                    
    [Test]                                                                                                                                                                                  
    public async Task TC24_CommentsInChronologicalOrder()
    {
        await InProgressTicketAsync();

        await TicketDetails.AddStepAsync("Comment 1: Requested serial number from user.");
        await TicketDetails.AddStepAsync("Comment 2: Serial number received.");

        await Expect(TicketDetails.LogItems).ToHaveCountAsync(2);
        await Expect(TicketDetails.LogItems.Nth(0)).ToContainTextAsync("Comment 1");
        await Expect(TicketDetails.LogItems.Nth(1)).ToContainTextAsync("Comment 2");
        await Expect(TicketDetails.LogItems.Nth(0).Locator("small")).Not.ToBeEmptyAsync();
        await Expect(TicketDetails.LogItems.Nth(1).Locator("small")).Not.ToBeEmptyAsync();
    }

    [Test]
    public async Task TC25_DeleteResolutionOfClosedTicket_Rejected()
    {
        var id = await InProgressTicketAsync();
        await TicketDetails.SaveResolutionAsync("Replaced faulty power adapter.");
        await TicketDetails.SetStatusAsync(id, "Closed");
        await TicketDetails.OpenAsync(id);
        await Expect(TicketDetails.StatusTag).ToHaveTextAsync("Closed");

        await Expect(TicketDetails.DeleteButtons).ToHaveCountAsync(0);

        // Saving a blank resolution is another way to delete it
        await TicketDetails.SaveResolutionAsync("");

        await TicketDetails.OpenAsync(id);
        await Expect(TicketDetails.ResolutionBox).ToHaveValueAsync("Replaced faulty power adapter.");
    }
}