namespace helpDesk.Tests.Features;

public class SignInTests : BaseTest
{
    [Test]
    public async Task UnknownEmail_ShowsNotRegistered()
    {
        await Context.ClearCookiesAsync();
        await SignIn.SignInAsync("nobody@helpdesk.test");
        await Expect(SignIn.Error).ToContainTextAsync("not registered");
    }

    [Test]
    public async Task SignOut_BlocksProtectedPages()
    {
        await Page.GetByRole(AriaRole.Button, new() { Name = "Sign out" }).ClickAsync();
        await Page.GotoAsync("/Users");
        await Expect(Page).ToHaveURLAsync(new Regex("/Account/SignIn"));
    }
}