namespace helpDesk.Tests.Pages;

public abstract class BasePage
{
    protected readonly IPage Page;
    protected BasePage(IPage page) => Page = page;
}