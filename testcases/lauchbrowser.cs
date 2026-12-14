using Microsoft.Playwright;
using System.Threading.Tasks;
using static Microsoft.Playwright.Assertions;

[TestClass]
public class Launch
{
    [TestMethod]
    public async Task BrowserLaunch()
    {
        var playwright = await Playwright.CreateAsync();
        var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions{ Headless = false});
        var page = await browser.NewPageAsync();
        
        await page.GotoAsync("https://practicetestautomation.com/practice-test-login/");
        
        await page.GetByLabel("Username").FillAsync("student");
        await page.GetByLabel("Password").FillAsync("Password123");
        // await page.GetByText("Submit").ClickAsync();
        await page.GetByRole(AriaRole.Button, new() {Name = "Submit"}).ClickAsync();
        await Expect(page.GetByText("Logged In Successfully")).ToBeVisibleAsync(); 
    }    
}