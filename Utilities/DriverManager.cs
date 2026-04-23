using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Remote;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;

namespace DGCloudTest.Utilities;

public static class DriverManager
{
    public static IWebDriver CreateDriver(string browser, bool isLocal, string hubUrl)
    {
        DriverOptions options = browser.ToLower() switch
        {
            "chrome" => new ChromeOptions(),
            "firefox" => new FirefoxOptions(),
            "edge" => new EdgeOptions(),
            _ => new ChromeOptions()
        };

        if (options is ChromeOptions chromeOptions)
        {
            chromeOptions.PageLoadStrategy = PageLoadStrategy.Eager;
            chromeOptions.AddArgument("--no-sandbox");
            chromeOptions.AddArgument("--disable-dev-shm-usage");
            chromeOptions.AddArgument("--disable-notifications");
            chromeOptions.AddArgument("--disable-infobars");
            chromeOptions.AddArgument("--disable-popup-blocking");
            chromeOptions.AddArgument("--disable-save-password-bubble");
            chromeOptions.AddArgument("--incognito");
            chromeOptions.AddArgument("--kiosk-printing");
            
            // Suppress Camera and Media prompts
            chromeOptions.AddArgument("--use-fake-ui-for-media-stream");
            chromeOptions.AddArgument("--use-fake-device-for-media-stream");
            chromeOptions.AddArgument("--disable-media-stream");
            
            // Disable password manager and other prompts
            chromeOptions.AddUserProfilePreference("credentials_enable_service", false);
            chromeOptions.AddUserProfilePreference("profile.password_manager_enabled", false);
            chromeOptions.AddUserProfilePreference("profile.default_content_setting_values.media_stream_camera", 2); // 2 is Block
        }

        if (isLocal)
        {
            return browser.ToLower() switch
            {
                "firefox" => new FirefoxDriver((FirefoxOptions)options),
                "edge" => new EdgeDriver((EdgeOptions)options),
                _ => new ChromeDriver((ChromeOptions)options)
            };
        }
        else
        {
            return new RemoteWebDriver(new Uri(hubUrl), options.ToCapabilities());
        }
    }
}
