using Microsoft.Playwright;

var headless = !args.Contains("--headed", StringComparer.OrdinalIgnoreCase);
var url = args.FirstOrDefault(argument =>
    !argument.StartsWith("--", StringComparison.Ordinal)) ?? "https://practicetestautomation.com/";

using var playwright = await Playwright.CreateAsync();
await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
{
    Headless = headless
});

var page = await browser.NewPageAsync();
await page.GotoAsync(url);

Console.WriteLine($"Loaded {url}");
Console.WriteLine($"Page title: {await page.TitleAsync()}");

if (!headless)
{
    Console.WriteLine("Press Enter to close the browser.");
    Console.ReadLine();
}
