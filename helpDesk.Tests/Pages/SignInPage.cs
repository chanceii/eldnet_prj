namespace helpDesk.Tests.Pages;

public class SignInPage : BasePage
{
    public SignInPage(IPage page) : base(page) { }

    public ILocator Error => Page.GetByTestId("signin-error");

    public async Task SignInAsync(string email)
    {
        await Page.GotoAsync("/Account/SignIn");
        await Page.GetByLabel("Email").FillAsync(email);
        await Page.GetByRole(AriaRole.Button, new() { Name = "Sign in" }).ClickAsync();
    }
}