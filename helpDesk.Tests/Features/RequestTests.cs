namespace helpDesk.Tests.Features;

public class RequestTests : BaseTest
{
    private async Task SubmitAsync(string subject, string email)
    {
        await Page.GotoAsync("/Request");
        await Page.GetByLabel("Full name").FillAsync("Outside User");
        await Page.GetByLabel("Email").FillAsync(email);
        await Page.GetByLabel("Department").FillAsync("Sales");
        await Page.GetByLabel("Subject").FillAsync(subject);
        await Page.GetByLabel("Description").FillAsync("Test request");
        await Page.GetByRole(AriaRole.Button, new() { Name = "Submit request" }).ClickAsync();
    }

    private async Task OpenFromQueueAsync(string subject)
    {
        await Page.GotoAsync("/Requests");
        await Page.GetByRole(AriaRole.Link, new() { Name = subject }).ClickAsync();
    }

    [Test]
    public async Task Request_CanBeConverted()
    {
        var subject = TestData.Unique("Public");
        await SubmitAsync(subject, subject + "@company.test");
        await Expect(Page.GetByTestId("request-code")).ToContainTextAsync("REQ-");

        await OpenFromQueueAsync(subject);
        await Page.GetByRole(AriaRole.Button, new() { Name = "Convert to ticket" }).ClickAsync();
        await Expect(Page.GetByTestId("request-status")).ToHaveTextAsync("Converted");
    }

    [Test]
    public async Task Reject_NeedsReason()
    {
        var subject = TestData.Unique("Reject");
        await SubmitAsync(subject, subject + "@company.test");
        await OpenFromQueueAsync(subject);
        await Page.GetByRole(AriaRole.Button, new() { Name = "Reject request" }).ClickAsync();
        await Expect(Page.Locator("#form-error")).ToContainTextAsync("reason");
    }
}