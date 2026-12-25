namespace PlaywrightTests;
using static Microsoft.Playwright.Assertions;

[TestClass][TestCategory("Login Scenarios")]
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
        await RunStepAsync("Navigate to login page", () => Page.GotoAsync(PageUrls.LoginHomepage));
        //call action method to enter username
        await RunStepAsync("Enter username", () => CurrentPage.Loginusername.FillAsync("student"));
        //call action method to enter password
        await RunStepAsync("Enter password", () => CurrentPage.Loginpassword.FillAsync("Password123"));
        //call action method to click submit button 
        await RunStepAsync("Submit login", () => Actions.ClickButton("submit"));
        //Assertion
        await RunStepAsync("Verify successful login", () => Actions.VerifyTextOnPage("success","Logged In Successfully"));
    }
    [TestMethod][TestCategory("Login Scenarios")]
    public async Task Correctusernamewrongpassword()
    {
        //launch browser
        //go to login
        //navigate to url - LoginHomepage
        await RunStepAsync("Navigate to login page", () => Page.GotoAsync(PageUrls.LoginHomepage));
        //call action method to enter username
        await RunStepAsync("Enter username", () => CurrentPage.Loginusername.FillAsync("incorrectUser"));
        //call action method to enter password
        await RunStepAsync("Enter password", () => CurrentPage.Loginpassword.FillAsync("Password123"));
        //call action method to click submit button 
        await RunStepAsync("Submit login", () => Actions.ClickButton("submit"));
        //Assertion
        await RunStepAsync("Verify username error", () => Actions.VerifyTextOnPage("error","Your username is invalid!"));
    }
    [TestMethod][TestCategory("Login Scenarios")]
    public async Task Wrongusernamecorrectpassword()
    {
        //launch browser
        //go to login
        //navigate to url - LoginHomepage
        await RunStepAsync("Navigate to login page", () => Page.GotoAsync(PageUrls.LoginHomepage));
        //call action method to enter username
        await RunStepAsync("Enter username", () => CurrentPage.Loginusername.FillAsync("student"));
        //call action method to enter password
        await RunStepAsync("Enter password", () => CurrentPage.Loginpassword.FillAsync("incorrectPassword"));
        //call action method to click submit button 
        await RunStepAsync("Submit login", () => Actions.ClickButton("submit"));
        //Assertion
        await RunStepAsync("Verify password error", () => Actions.VerifyTextOnPage("error","Your password is invalid!"));
    }
    [TestMethod][TestCategory("Login Scenarios")]
    public async Task Wrongusernamewrongpassword()
    {
        //launch browser
        //go to login
        //navigate to url - LoginHomepage
        await RunStepAsync("Navigate to login page", () => Page.GotoAsync(PageUrls.LoginHomepage));
        //call action method to enter username
        await RunStepAsync("Enter username", () => CurrentPage.Loginusername.FillAsync("incorrectusername"));
        //call action method to enter password
        await RunStepAsync("Enter password", () => CurrentPage.Loginpassword.FillAsync("incorrectPassword"));
        //call action method to click submit button 
        await RunStepAsync("Submit login", () => Actions.ClickButton("submit"));
        //Assertion
        await RunStepAsync("Verify username error", () => Actions.VerifyTextOnPage("error","Your username is invalid!"));
    }
}