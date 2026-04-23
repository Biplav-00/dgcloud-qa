using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace DGCloudTest.Utilities;

public static class WebDriverExtensions
{
    public static IWebElement WaitUntilVisible(this IWebDriver driver, By locator, int seconds = 30)
    {
        var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(seconds));
        return wait.Until(ExpectedConditions.ElementIsVisible(locator));
    }

    public static IWebElement WaitUntilClickable(this IWebDriver driver, By locator, int seconds = 30)
    {
        var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(seconds));
        return wait.Until(ExpectedConditions.ElementToBeClickable(locator));
    }

    public static void SafeClick(this IWebDriver driver, By locator, int seconds = 30)
    {
        var element = driver.WaitUntilClickable(locator, seconds);
        element.Click();
    }

    public static void SafeClick(this IWebDriver driver, IWebElement element)
    {
        // Simple click for already found elements
        element.Click();
    }

    public static void SafeSendKeys(this IWebDriver driver, By locator, string text, bool clear = true, int seconds = 30)
    {
        var element = driver.WaitUntilVisible(locator, seconds);
        if (clear)
        {
            try
            {
                element.Clear();
            }
            catch (InvalidElementStateException)
            {
                // Fallback for elements that don't support Clear()
            }
        }
        element.SendKeys(text);
    }

    /// <summary>
    /// Uses Thread.Sleep on local execution to account for fast animation rendering without overloading polling,
    /// but uses an explicit driver wait equivalent for Docker grid execution to manage network payload stability.
    /// </summary>
    public static void SmartWait(this IWebDriver driver, int seconds)
    {
        bool isLocal = Environment.GetEnvironmentVariable("IS_LOCAL_SETUP")?.ToLower() == "true";
        if (isLocal)
        {
            System.Threading.Thread.Sleep(seconds * 1000);
        }
        else
        {
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(seconds));
            try { wait.Until(d => false); } catch (WebDriverTimeoutException) { }
        }
    }
}
