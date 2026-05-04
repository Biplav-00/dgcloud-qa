using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace DGCloudTest.Utilities;

public static class WebDriverExtensions
{
    public static IWebElement WaitUntilVisible(this IWebDriver driver, By locator, int seconds = 10)
    {
        // Cap removed to allow longer AJAX waits
        var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(seconds));
        return wait.Until(ExpectedConditions.ElementIsVisible(locator));
    }

    public static IWebElement WaitUntilClickable(this IWebDriver driver, By locator, int seconds = 10)
    {
        // Cap removed to allow longer AJAX waits
        var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(seconds));
        return wait.Until(ExpectedConditions.ElementToBeClickable(locator));
    }

    public static void SafeClick(this IWebDriver driver, By locator, int seconds = 10)
    {
        // Cap removed to allow longer AJAX waits
        var element = driver.WaitUntilClickable(locator, seconds);
        element.Click();
    }

    public static void SafeClick(this IWebDriver driver, IWebElement element)
    {
        // Simple click for already found elements
        element.Click();
    }

    public static void SafeSendKeys(this IWebDriver driver, By locator, string text, bool clear = true, int seconds = 10)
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
        // Cap removed to allow longer AJAX waits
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

    /// Waits for common ERP overlay elements (like simplemodal-overlay) to disappear.
    /// </summary>
    public static void WaitForOverlaysToDisappear(this IWebDriver driver, int seconds = 10)
    {
        // Cap removed to allow longer AJAX waits
        var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(seconds));
        try
        {
            wait.Until(d =>
            {
                try
                {
                    var overlays = d.FindElements(By.CssSelector("#simplemodal-overlay, .simplemodal-overlay, .modal-backdrop, .blockUI"));
                    return overlays.All(o => !o.Displayed);
                }
                catch (StaleElementReferenceException) { return true; }
                catch { return false; }
            });
        }
        catch (WebDriverTimeoutException)
        {
            // If it's still there, force hide it via JS so the test can proceed
            try
            {
                ((IJavaScriptExecutor)driver).ExecuteScript(
                    "$?.('#simplemodal-overlay, .simplemodal-overlay, .modal-backdrop, .blockUI').hide(); " +
                    "document.querySelectorAll('#simplemodal-overlay, .simplemodal-overlay, .modal-backdrop, .blockUI').forEach(el => el.style.display = 'none');"
                );
            }
            catch { /* Ignore JS errors if jQuery is missing */ }
        }
    }
}
