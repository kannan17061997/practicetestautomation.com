using Microsoft.Playwright;

public class CommonActions
{   private readonly IPage _page;
    public CommonActions(IPage page)
    {
        _page = page;
    }

// public async task entertext(ILocator locator,string inputvalue)
// {
//     ILocator value = page.Locator(locator);
//     await value.InputValueAsync();
// }

    public async Task ClickButton(string inputvalue)
    {
        ILocator locator = _page.Locator("//button[@id='" + inputvalue + "']");
        await locator.ClickAsync();
    }
}