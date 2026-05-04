using OpenQA.Selenium;
using DGCloudTest.Utilities;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace DGCloudTest.Pages.Shared;

public class NavigationPage : BasePage
{
    public NavigationPage(IWebDriver driver) : base(driver) { }

    private readonly By _userProfileDropdown = By.XPath("//span[contains(text(), 'Dtrg Network')]");
    private readonly By _changeRoleLink = By.LinkText("Change Role");
    private readonly By _roleSelect2Container = By.CssSelector(".select2-selection--single");
    private readonly By _roleSearchInput = By.CssSelector(".select2-search__field");
    private readonly By _switchRoleBtn = By.CssSelector("input[value='Switch Role']");

    public void SwitchRole(string roleName)
    {
        // Ensure no modals are blocking the click
        Driver.WaitForOverlaysToDisappear();

        // 1. Click user profile to open menu (Using JS to avoid header interception)
        var profile = Driver.WaitUntilVisible(_userProfileDropdown);
        ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].click();", profile);
        
        // 2. Click Change Role (Using JS to avoid header interception)
        var changeRole = Driver.WaitUntilVisible(_changeRoleLink);
        ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].click();", changeRole);
        
        // 3. Select Role using Select2 logic
        Driver.SafeClick(_roleSelect2Container);
        Driver.SmartWait(1); // Wait for dropdown animation
        Driver.SwitchTo().ActiveElement().SendKeys(roleName);
        Driver.SwitchTo().ActiveElement().SendKeys(Keys.Enter);
        
        // 4. Submit and Wait for reload
        Driver.SafeClick(_switchRoleBtn);
        
        // Wait for the dashboard to be ready before navigating away
        var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));
        wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException), typeof(NoSuchElementException));
        wait.Until(d => {
            if (d.Url.Contains("Home/Index")) return true;
            try { return d.FindElement(_userProfileDropdown).Displayed; }
            catch { return false; }
        });
    }

    public void NavigateToPatientEntry()
    {
        Logger.Info("Navigating to Patient Entry URL...");
        Driver.Navigate().GoToUrl($"{Config.AppBaseUrl}/Patient/NewPatientEntry");
        
        // Verify we are actually on the page and the form is ready
        var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));
        wait.Until(d => d.Url.Contains("Patient", StringComparison.OrdinalIgnoreCase));
        
        // Wait specifically for the first name input to ensure the form is loaded
        wait.Until(ExpectedConditions.ElementIsVisible(By.Id("txtFirstName")));
        
        Logger.Info("Arrived at Patient Entry Form.");
    }
}
