using OpenQA.Selenium;
using DGCloudTest.Utilities;

namespace DGCloudTest.Pages.Shared;

public class LoginPage : BasePage
{
    public LoginPage(IWebDriver driver) : base(driver) { }

    private readonly By _usernameInput = By.CssSelector("input#login");
    private readonly By _passwordInput = By.CssSelector("input#pass");
    private readonly By _domainInput = By.CssSelector("input#domain");
    private readonly By _loginBtn = By.TagName("button");

    public void Login(string username, string password, string domain = "")
    {
        Driver.SafeSendKeys(_usernameInput, username);
        Driver.SafeSendKeys(_passwordInput, password);
        
        if (!string.IsNullOrEmpty(domain))
        {
            Driver.SafeSendKeys(_domainInput, domain);
        }
        
        Driver.SafeClick(_loginBtn);
    }
}
