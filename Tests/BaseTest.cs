using OpenQA.Selenium;
using DGCloudTest.Utilities;
using Allure.Net.Commons;
using Allure.NUnit;
using Allure.NUnit.Attributes;

namespace DGCloudTest;

[AllureNUnit]
[FixtureLifeCycle(LifeCycle.InstancePerTestCase)]
public abstract class BaseTest
{
    protected IWebDriver Driver;
    protected string HubUrl;
    protected bool IsLocal;

    [SetUp]
    public void Setup()
    {
        DotNetEnv.Env.TraversePath().Load();

        IsLocal = GetEnvVar("IS_LOCAL_SETUP").ToLower() == "true";
        HubUrl = GetEnvVar("SEL_GRID_HUB_URL");

        Driver = DriverManager.CreateDriver("chrome", IsLocal, HubUrl);
        Driver.Manage().Window.Maximize();
    }

    [TearDown]
    public void Teardown()
    {
        try
        {
            if (NUnit.Framework.TestContext.CurrentContext.Result.Outcome.Status == NUnit.Framework.Interfaces.TestStatus.Failed)
            {
                TakeScreenshot(NUnit.Framework.TestContext.CurrentContext.Test.Name);
            }
        }
        catch (Exception ex)
        {
            Logger.Error("Error capturing screenshot: " + ex.Message);
        }
        finally
        {
            Driver?.Quit();
            Driver?.Dispose();
        }
    }

    protected void TakeScreenshot(string name)
    {
        if (Driver is ITakesScreenshot ts)
        {
            var screenshot = ts.GetScreenshot();
            var path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, $"{name}_{DateTime.Now.Ticks}.png");
            screenshot.SaveAsFile(path);
            AllureApi.AddAttachment(name, "image/png", path);
        }
    }

    protected string GetEnvVar(string key)
    {
        var value = Environment.GetEnvironmentVariable(key);
        if (string.IsNullOrEmpty(value))
        {
            throw new Exception($"Environment variable '{key}' is missing.");
        }
        return value;
    }

    /// <summary>
    /// Reusable method to authenticate and switch to the desired role module.
    /// Can be utilized by any test inheriting from BaseTest.
    /// </summary>
    protected void LoginAndSwitchRole(string targetRole)
    {
        string appUrl = GetEnvVar("APP_BASE_URL");
        string user = GetEnvVar("APP_USERNAME");
        string pass = GetEnvVar("APP_PASSWORD");

        Driver.Navigate().GoToUrl(appUrl + "/Authentication/Login");
        
        var loginPage = new Pages.LoginPage(Driver);
        loginPage.Login(user, pass);
        
        Driver.SmartWait(3); // Allow login redirect

        var navPage = new Pages.NavigationPage(Driver);
        navPage.SwitchRole(targetRole);
        
        Driver.SmartWait(3); // Allow role switch redirect
        Logger.Info($"[BaseTest] Authenticated and switched to role: {targetRole}");
    }
}
