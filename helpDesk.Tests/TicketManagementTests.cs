using helpDesk.Test;
using Microsoft.Playwright;
using System.Text.RegularExpressions;

namespace helpDesk.Tests;

[TestFixture]
public class TicketManagementTests : BaseTest
{
    private async Task<string> NewRequesterAsync()
    {
        var name = Helpers.Unique("Req");
        await Page.CreateUserAsync(name, name + "@company.test", "IT");
        return name;
    }
    private async Task AssertFormRedisplayedAsync(string subject)
    {
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "New ticket" })).ToBeVisibleAsync();
        await Expect(Page.GetByLabel("Subject")).ToHaveValueAsync(subject);
    }
    private async Task AssertNoTicketAsync(string subject)
    {
        await Page.GotoAsync("/Tickets");
        await Expect(Page.GetByRole(AriaRole.Link, new() { Name = subject })).ToHaveCountAsync(0);
    }

    [Test]
    public async Task TC06_SubmitTicket_ValidData()
    {
        var requester = await NewRequesterAsync();
        var subject = Helpers.Unique("Laptop");

        await Page.CreateTicketAsync(subject, requester, "Laptop does not power on.", "Hardware", "High");

        await Expect(Page).ToHaveURLAsync(new Regex(@"/Tickets/Details/\d+"));
        await Expect(Page.Locator("h2")).ToContainTextAsync(subject);
        await Expect(Page.GetByText("Laptop does not power on.")).ToBeVisibleAsync();
        await Expect(Page.Locator("dl")).ToContainTextAsync("Hardware");
        await Expect(Page.Locator("span.tag.p-high")).ToHaveTextAsync("High");
    }

    [Test]
    public async Task TC07_SubmitTicket_MissingCategory()
    {
        var requester = await NewRequesterAsync();
        var subject = Helpers.Unique("NoCategory");

        await Page.CreateTicketAsync(subject, requester, "Laptop does not power on.",
            priority: "High", rawCategory: "");

        await Expect(Page).Not.ToHaveURLAsync(new Regex(@"/Tickets/Details/\d+"));
        await AssertFormRedisplayedAsync(subject);
        await AssertNoTicketAsync(subject);
    }

    [TestCase("Urgent-Plus")]
    [TestCase("99")]
    public async Task TC08_SubmitTicket_UndefinedPriority(string badPriority)
    {
        var requester = await NewRequesterAsync();
        var subject = Helpers.Unique("BadPriority");

        await Page.CreateTicketAsync(subject, requester, "Email not syncing.",
            category: "Software", rawPriority: badPriority);
        await AssertFormRedisplayedAsync(subject);
        await AssertNoTicketAsync(subject);
    }

    [Test]
    public async Task TC09_NewTickets_UniqueIdAndOpenStatus()
    {
        var requester = await NewRequesterAsync();

        await Page.CreateTicketAsync(Helpers.Unique("TicketA"), requester, "Issue A", "Software", "Low");
        var idA = Regex.Match(Page.Url, @"/Tickets/Details/(\d+)").Groups[1].Value;
        await Expect(Page.Locator("span.tag.s-open")).ToHaveTextAsync("Open");

        await Page.CreateTicketAsync(Helpers.Unique("TicketB"), requester, "Issue B", "Software", "Low");
        var idB = Regex.Match(Page.Url, @"/Tickets/Details/(\d+)").Groups[1].Value;

        Assert.That(idA, Is.Not.Empty);
        Assert.That(idB, Is.Not.Empty);
        Assert.That(idB, Is.Not.EqualTo(idA));
    }

    [Test]
    public async Task TC10_SubmitTicket_EmptyDescription()
    {
        var requester = await NewRequesterAsync();
        var subject = Helpers.Unique("NoDescription");

        await Page.CreateTicketAsync(subject, requester, "", "Software", "Low");

        await Expect(Page.Locator("span[data-valmsg-for='Description']")).ToContainTextAsync("required");
        await AssertNoTicketAsync(subject);
    }
}