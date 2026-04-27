using OpenQA.Selenium;
using DGCloudTest.Utilities;

namespace DGCloudTest.Pages.Shared;

public abstract class BasePage
{
    protected IWebDriver Driver;

    protected BasePage(IWebDriver driver)
    {
        Driver = driver;
    }

    // Common actions available to all pages
    public string GetPageTitle() => Driver.Title;
    public string GetPageUrl() => Driver.Url;
    
    public void NavigateTo(string url) => Driver.Navigate().GoToUrl(url);
}
