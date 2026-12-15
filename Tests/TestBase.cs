using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;
using PlaywrightTests.Framework;

namespace PlaywrightTests.Tests;

public abstract class TestBase
{
    private IPlaywright? _playwright;
    private IBrowser? _browser;
    private IBrowserContext? _context;

    protected IPage Page { get; private set; } = null!;

    [TestInitialize]
    public async Task InitializeAsync()
    {
        _playwright = await Playwright.CreateAsync();
        _browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Headless = true,
        });
        _context = await _browser.NewContextAsync(new BrowserNewContextOptions
        {
            BaseURL = TestSettings.BaseUrl,
        });
        Page = await _context.NewPageAsync();
        Page.SetDefaultTimeout(10_000);
        Page.SetDefaultNavigationTimeout(30_000);
    }

    [TestCleanup]
    public async Task CleanupAsync()
    {
        try
        {
            if (_context is not null)
            {
                await _context.CloseAsync();
            }
        }
        finally
        {
            try
            {
                if (_browser is not null)
                {
                    await _browser.CloseAsync();
                }
            }
            finally
            {
                _playwright?.Dispose();
            }
        }
    }
}
