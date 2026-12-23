using Microsoft.Playwright;

public class Loginpage
{
public readonly IPage _page;
public Loginpage(IPage Page)
    {
        _page = Page;
    }
 public ILocator Loginusername => _page.Locator("//input[@id='username']");
 public ILocator Loginpassword => _page.Locator("//input[@id='password']");
}