using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;

namespace helpDesk.Test
{
    public class BaseTest : PageTest
    {
        public override BrowserNewContextOptions ContextOptions() => new()
        {
            BaseURL = "https://localhost:7138",
            IgnoreHTTPSErrors = true
        };
    }
}
