using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;
using PlaywrightTests.Framework.Pages;

namespace PlaywrightTests.Tests;

[TestClass]
public sealed class LoginTests : TestBase
{
    [TestMethod]
    [TestCategory("Smoke")]
    public async Task ValidCredentialsOpenSuccessfulLoginPage()
    {
        var loginPage = new LoginPage(Page);

        await loginPage.OpenAsync();
        await loginPage.LoginAsync("student", "Password123");

        Assert.IsTrue(
            Page.Url.EndsWith("/logged-in-successfully/", StringComparison.Ordinal),
            $"Expected the successful-login URL, but was '{Page.Url}'.");
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Logged In Successfully" }))
            .ToBeVisibleAsync();
        await Expect(Page.GetByRole(AriaRole.Link, new() { Name = "Log out" })).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task InvalidPasswordDisplaysError()
    {
        var loginPage = new LoginPage(Page);

        await loginPage.OpenAsync();
        await loginPage.LoginAsync("student", "wrong-password");

        await Expect(Page.GetByText("Your password is invalid!")).ToBeVisibleAsync();
    }
}
