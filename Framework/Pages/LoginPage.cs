using Microsoft.Playwright;

namespace PlaywrightTests.Framework.Pages;

public sealed class LoginPage(IPage page)
{
    private readonly IPage _page = page;

    public async Task OpenAsync() =>
        await _page.GotoAsync("practice-test-login/");

    public async Task LoginAsync(string username, string password)
    {
        await _page.GetByLabel("Username").FillAsync(username);
        await _page.GetByLabel("Password").FillAsync(password);
        await _page.GetByRole(AriaRole.Button, new() { Name = "Submit" }).ClickAsync();
    }
}
