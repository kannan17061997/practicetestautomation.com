namespace PlaywrightTests;
using static Microsoft.Playwright.Assertions;

[TestClass]
public class Logintesting : BrowserLaunch
{   
    [TestMethod]
    public async Task correctusernamepassword()
    {
        var CurrentPage = new Loginpage(Page);
        var actions = new CommonActions(Page);
        //launch browser
        //go to login
        //navigate to url - LoginHomepage
        await Page.GotoAsync(PageUrls.LoginHomepage);
        //call action method to enter username
        await CurrentPage.Loginusername.FillAsync("student");
        //call action method to enter password
        await CurrentPage.Loginpassword.FillAsync("Password123");
        //call action method to click submit button 
        await actions.ClickButton("submit");
    }
    public async Task correctusernamewrongpassword()
    {
        
    }
    public async Task wrongusernamecorrectpassword()
    {
        
    }
    public async Task wrongusernamewrongpassword()
    {
        
    }
}