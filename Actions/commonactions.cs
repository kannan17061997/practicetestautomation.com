using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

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
    public async Task VerifyTextOnPage(string id,string text)
    {
        try
        {
            await Expect(_page.GetByText(text)).ToBeVisibleAsync();    
        }
        catch
        {
            await Expect(_page.Locator("#"+id)).ToHaveTextAsync(text);    
        }
    }
}