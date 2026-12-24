namespace PlaywrightTests;
using static Microsoft.Playwright.Assertions;

[TestClass]
public class Logintesting : BrowserLaunch
{   
    private Loginpage CurrentPage => new Loginpage(Page);
    private CommonActions Actions => new CommonActions(Page);
    [TestMethod]
    public async Task Correctusernamepassword()
    {
        //launch browser
        //go to login
        //navigate to url - LoginHomepage
        await Page.GotoAsync(PageUrls.LoginHomepage);
        //call action method to enter username
        await CurrentPage.Loginusername.FillAsync("student");
        //call action method to enter password
        await CurrentPage.Loginpassword.FillAsync("Password123");
        //call action method to click submit button 
        await Actions.ClickButton("submit");
        //Assertion
        await Actions.VerifyTextOnPage("success","Logged In Successfully");
    }
    [TestMethod]
    public async Task Correctusernamewrongpassword()
    {
        //launch browser
        //go to login
        //navigate to url - LoginHomepage
        await Page.GotoAsync(PageUrls.LoginHomepage);
        //call action method to enter username
        await CurrentPage.Loginusername.FillAsync("incorrectUser");
        //call action method to enter password
        await CurrentPage.Loginpassword.FillAsync("Password123");
        //call action method to click submit button 
        await Actions.ClickButton("submit");
        //Assertion
        await Actions.VerifyTextOnPage("error","Your username is invalid!");   
    }
    [TestMethod]
    public async Task Wrongusernamecorrectpassword()
    {
        //launch browser
        //go to login
        //navigate to url - LoginHomepage
        await Page.GotoAsync(PageUrls.LoginHomepage);
        //call action method to enter username
        await CurrentPage.Loginusername.FillAsync("student");
        //call action method to enter password
        await CurrentPage.Loginpassword.FillAsync("incorrectPassword");
        //call action method to click submit button 
        await Actions.ClickButton("submit");
        //Assertion
        await Actions.VerifyTextOnPage("error","Your password is invalid!");  
    }
    [TestMethod]
    public async Task Wrongusernamewrongpassword()
    {
        //launch browser
        //go to login
        //navigate to url - LoginHomepage
        await Page.GotoAsync(PageUrls.LoginHomepage);
        //call action method to enter username
        await CurrentPage.Loginusername.FillAsync("incorrectUser");
        //call action method to enter password
        await CurrentPage.Loginpassword.FillAsync("incorrectPassword");
        //call action method to click submit button 
        await Actions.ClickButton("submit");
        //Assertion
        await Actions.VerifyTextOnPage("error","Your username is invalid!"); 
    }
}