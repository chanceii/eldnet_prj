using helpDesk.Test;
using Microsoft.Playwright;
using NUnit.Framework;

namespace helpDesk.Tests;

[TestFixture]
public class SmokeTests : BaseTest
{
    [Test]
    public async Task Dashboard_Loads()
    {
        await Page.GotoAsync("/");
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Dashboard" })).ToBeVisibleAsync();
    }
}