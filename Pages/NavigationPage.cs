using OpenQA.Selenium;
using DGCloudTest.Utilities;
using OpenQA.Selenium.Support.UI;

namespace DGCloudTest.Pages;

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
        // 1. Click user profile to open menu
        Driver.SafeClick(_userProfileDropdown);
        
        // 2. Click Change Role
        Driver.SafeClick(_changeRoleLink);
        
        // 3. Select Role using Select2 logic
        Driver.SafeClick(_roleSelect2Container);
        Driver.SmartWait(1); // Wait for dropdown animation
        Driver.SwitchTo().ActiveElement().SendKeys(roleName);
        Driver.SwitchTo().ActiveElement().SendKeys(Keys.Enter);
        
        // 4. Submit and Wait for reload
        Driver.SafeClick(_switchRoleBtn);
        
        // Wait for the dashboard to be ready before navigating away
        var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(15));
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
        string baseUrl = Environment.GetEnvironmentVariable("APP_BASE_URL");
        if (string.IsNullOrEmpty(baseUrl)) throw new Exception("Environment variable 'APP_BASE_URL' is missing.");
        
        Driver.Navigate().GoToUrl($"{baseUrl}/Patient/NewPatientEntry");
        
        // Verify we are actually on the page
        var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(15));
        wait.Until(d => d.Url.Contains("Patient", StringComparison.OrdinalIgnoreCase));
        Logger.Info("Arrived at Patient Entry Form.");
    }
}
