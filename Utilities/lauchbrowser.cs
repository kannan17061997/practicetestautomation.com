using System.Text.Json;
using Microsoft.Playwright;
using Microsoft.Playwright.MSTest;
using Microsoft.VisualStudio.TestTools.UnitTesting;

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

    private long _testStartedAt;
    private readonly List<AllureStepResult> _steps = new();

    public override TestContext TestContext { get; set; } = null!;

    protected async Task RunStepAsync(string name, Func<Task> action)
    {
        var step = new AllureStepResult
        {
            name = name,
            status = "passed",
            stage = "finished",
            start = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
        };
        _steps.Add(step);

        try
        {
            await action();
        }
        catch (Exception exception)
        {
            step.status = "failed";
            step.statusDetails = new
            {
                message = exception.Message,
                trace = exception.ToString()
            };
            throw;
        }
        finally
        {
            step.stop = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        }
    }

    [TestInitialize]
    public void StartAllureTest()
    {
        _testStartedAt = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
    }

    [TestCleanup]
    public async Task WriteAllureResult()
    {
        var outcome = TestContext.CurrentTestOutcome;
        var status = outcome switch
        {
            UnitTestOutcome.Passed => "passed",
            UnitTestOutcome.Failed => "failed",
            UnitTestOutcome.Timeout or UnitTestOutcome.Aborted => "broken",
            UnitTestOutcome.Inconclusive or UnitTestOutcome.NotRunnable => "skipped",
            _ => "unknown"
        };
        var resultId = Guid.NewGuid().ToString();
        var resultsDirectory = Environment.GetEnvironmentVariable("ALLURE_RESULTS_DIRECTORY");
        if (string.IsNullOrWhiteSpace(resultsDirectory))
        {
            resultsDirectory = Path.Combine(TestContext.TestRunDirectory, "allure-results");
        }

        Directory.CreateDirectory(resultsDirectory);

        var attachments = new List<object>();
        if (outcome == UnitTestOutcome.Failed)
        {
            var screenshotId = Guid.NewGuid().ToString();
            var screenshotName = $"{screenshotId}-attachment.png";
            var screenshot = await Page.ScreenshotAsync(new PageScreenshotOptions { FullPage = true });
            await File.WriteAllBytesAsync(Path.Combine(resultsDirectory, screenshotName), screenshot);
            attachments.Add(new
            {
                name = "Failure screenshot",
                source = screenshotName,
                type = "image/png"
            });
        }

        var stoppedAt = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        var result = new
        {
            uuid = resultId,
            name = TestContext.TestName,
            fullName = $"{GetType().FullName}.{TestContext.TestName}",
            status,
            stage = "finished",
            start = _testStartedAt,
            stop = stoppedAt,
            statusDetails = outcome == UnitTestOutcome.Failed
                ? new { message = "Test failed. See the MSTest TRX result for failure details." }
                : null,
            labels = new[]
            {
                new { name = "suite", value = GetType().Name },
                new { name = "framework", value = "MSTest" },
                new { name = "language", value = "C#" },
                new { name = "host", value = Environment.MachineName }
            },
            attachments,
            steps = _steps
        };

        var resultJson = JsonSerializer.Serialize(result);
        await File.WriteAllTextAsync(
            Path.Combine(resultsDirectory, $"{resultId}-result.json"),
            resultJson);
    }

    private sealed class AllureStepResult
    {
        public string name { get; set; } = string.Empty;
        public string status { get; set; } = string.Empty;
        public string stage { get; set; } = string.Empty;
        public long start { get; set; }
        public long stop { get; set; }
        public object? statusDetails { get; set; }
        public IReadOnlyList<AllureStepResult> steps { get; } = Array.Empty<AllureStepResult>();
        public IReadOnlyList<object> attachments { get; } = Array.Empty<object>();
    }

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
