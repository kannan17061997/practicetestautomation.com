using Microsoft.Playwright;
using Microsoft.Playwright.MSTest;

public abstract class BrowserLaunch : PageTest
{
    // private IPlaywright? playwright;
    // private IBrowser? browser;
    // protected IPage page = null!;
    // [TestInitialize]
    // public async Task Setup()
    // {
    //     playwright = await Playwright.CreateAsync();
    //     browser = await playwright.Chromium.LaunchAsync(
    //         new BrowserTypeLaunchOptions{ Headless = false});
    //     page = await browser.NewPageAsync();
    // }
    // [TestCleanup]
    // public async Task Teardown()
    // {
    //     if (browser is not null)
    //     {
    //         await browser.CloseAsync();
    //     }
    //     playwright?.Dispose();
    // }
    public override Task<BrowserTypeLaunchOptions?> LaunchOptionsAsync()
{
    return Task.FromResult<BrowserTypeLaunchOptions?>(
        new BrowserTypeLaunchOptions { Headless = false });
}

    public override BrowserNewContextOptions ContextOptions()
    {
        return new BrowserNewContextOptions
        {
            // ViewportSize = new ViewportSize { Width = 1920, Height = 1080 },
        };
    }
}
