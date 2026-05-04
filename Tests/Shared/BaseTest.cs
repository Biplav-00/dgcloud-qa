using OpenQA.Selenium;
using DGCloudTest.Utilities;
using Allure.Net.Commons;
using Allure.NUnit;
using Allure.NUnit.Attributes;
using DGCloudTest.Pages.Shared;
using NUnit.Framework;

namespace DGCloudTest.Tests.Shared;

[AllureNUnit]
[FixtureLifeCycle(LifeCycle.InstancePerTestCase)]
public abstract class BaseTest
{
    protected IWebDriver Driver;
    protected string HubUrl;
    protected bool IsLocal;
    protected static string? SharedPatientId;

    // Single source of truth for all test output paths
    protected static readonly string ProjectRoot = Path.GetFullPath(
        Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", ".."));
    protected static readonly string TestResultsDir = Path.Combine(ProjectRoot, "TestResults");

    [SetUp]
    public void Setup()
    {
        DotNetEnv.Env.TraversePath().Load();
        Config.Validate();

        IsLocal = Config.IsLocalSetup;
        HubUrl = Config.SelGridHubUrl;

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
            
            string screenshotDir = Path.Combine(TestResultsDir, "Screenshots");
            Directory.CreateDirectory(screenshotDir);

            string fileName = $"{name}_{DateTime.Now:yyyyMMdd_HHmmss}.png";
            string fullPath = Path.Combine(screenshotDir, fileName);
            
            screenshot.SaveAsFile(fullPath);
            
            // Attach to Allure for easy viewing in the report
            AllureApi.AddAttachment(name, "image/png", fullPath);
            Logger.Info($"[BaseTest] Failure screenshot captured: {fullPath}");
        }
    }


    /// <summary>
    /// Ensures the driver is authenticated and on the correct role module.
    /// If not logged in, it performs a full login.
    /// If already logged in, it simply switches the role.
    /// </summary>
    protected void EnsureRole(string targetRole)
    {
        // Simple check: are we already on an internal page?
        bool isLoggedIn = Driver.Url.Contains(Config.AppBaseUrl) && !Driver.Url.Contains("Login");

        if (!isLoggedIn)
        {
            Logger.Info($"[BaseTest] Not logged in. Performing full login for role: {targetRole}");
            LoginAndSwitchRole(targetRole);
        }
        else
        {
            Logger.Info($"[BaseTest] Already logged in. Switching role to: {targetRole}");
            var navPage = new NavigationPage(Driver);
            navPage.SwitchRole(targetRole);
        }
    }

    /// <summary>
    /// Performs a full login flow. Internal use only or for explicit re-login.
    /// </summary>
    protected void LoginAndSwitchRole(string targetRole)
    {
        string appUrl = Config.AppBaseUrl;
        string user = Config.AppUsername;
        string pass = Config.AppPassword;

        Driver.Navigate().GoToUrl(appUrl + "/Authentication/Login");
        
        var loginPage = new LoginPage(Driver);
        loginPage.Login(user, pass);
        
        Driver.SmartWait(3); // Allow login redirect

        var navPage = new NavigationPage(Driver);
        navPage.SwitchRole(targetRole);
        
        Driver.SmartWait(3); // Allow role switch redirect
        Logger.Info($"[BaseTest] Authenticated and switched to role: {targetRole}");
    }

    /// <summary>
    /// Centralized helper to register a new patient and return the captured PID.
    /// Used by both Patient and Doctor modules for E2E flows.
    /// </summary>
    protected string RegisterNewPatient()
    {
        Logger.Info("[BaseTest] Starting fresh patient registration...");
        
        EnsureRole("Receptionist");

        var navPageRef = new NavigationPage(Driver);
        var patientPage = new Pages.Hospital.Patient.PatientPage(Driver);
        
        navPageRef.NavigateToPatientEntry();

        var faker = new Bogus.Faker();
        string firstName = faker.Name.FirstName();
        string lastName = faker.Name.LastName();
        string age = faker.Random.Number(1, 99).ToString();
        string mobile = faker.Phone.PhoneNumber("##########");
        string address = faker.Address.City();

        Logger.Info($"[BaseTest] Registering: {firstName} {lastName}, Mobile: {mobile}");

        patientPage.FillNewPatientForm(firstName, lastName, age, mobile, address);
        
        // Optimization: Wait specifically for the button to be clickable before clicking
        Driver.SmartWait(2); 
        Driver.WaitForOverlaysToDisappear();
        patientPage.ClickAddPatientInfo();
        patientPage.ConfigureTicket("Private OPD", "", ""); 
        
        // Wait for PID to be visible in the ticket modal or main page
        string pid = patientPage.GetPatientId();
        
        if (string.IsNullOrEmpty(pid))
        {
            // Fallback: try one more wait
            Driver.SmartWait(2);
            pid = patientPage.GetPatientId();
        }

        SharedPatientId = pid;
        Logger.Info($"[BaseTest] Registration Complete. Shared PID: {SharedPatientId}");

        // Cleanup: ensure any registration-related modals/overlays are gone
        Driver.WaitForOverlaysToDisappear();

        return pid;
    }

    /// <summary>
    /// Performs a full registration, print blank, and billing verification flow.
    /// Returns the PID and captured Bill Number.
    /// </summary>
    protected (string pid, string billNo) RegisterAndVerifyPatientFlow()
    {
        string pid = RegisterNewPatient();
        var patientPage = new Pages.Hospital.Patient.PatientPage(Driver);
        var billVerifyPage = new Pages.Hospital.Patient.BillVerificationPage(Driver);
        
        Logger.Info("[BaseTest] Proceeding to Print Blank and create Bill...");
        patientPage.ClickPrintBlank();
        patientPage.HandlePrintWindow();
        
        string billNo = CaptureAndVerifyBillInternal(pid, patientPage, billVerifyPage);
        return (pid, billNo);
    }

    protected string CaptureAndVerifyBillInternal(string pid, Pages.Hospital.Patient.PatientPage patientPage, Pages.Hospital.Patient.BillVerificationPage billVerifyPage)
    {
        // 0. Ensure we are on a Billing page before proceeding
        var wait = new OpenQA.Selenium.Support.UI.WebDriverWait(Driver, TimeSpan.FromSeconds(10));
        try {
            wait.Until(d => d.Url.Contains("Cashier") || d.Url.Contains("Invoice") || d.Url.Contains("Billing"));
            Logger.Info($"[BaseTest] Confirmed billing page for PID {pid}. URL: {Driver.Url}");
        } catch {
            Logger.Warn($"[BaseTest] Not clearly on billing page for PID {pid}. Current URL: {Driver.Url}");
        }

        string billNo = patientPage.ClickSaveAndPrintBill();
        
        // 1. Navigate once to Accounting page
        billVerifyPage.NavigateTo();
        billVerifyPage.SearchByPatientId(pid);

        // 2. If capture failed earlier, retrieve it from the table now
        if (string.IsNullOrEmpty(billNo))
        {
            Logger.Warn("[BaseTest] Bill No not captured from invoice window. Using fallback from Accounting page.");
            billNo = billVerifyPage.GetLatestBillNo();
        }

        Assert.That(billNo, Is.Not.Null.And.Not.Empty, "Bill No should be captured.");

        // 3. Perform final verification
        bool isFound = billVerifyPage.IsBillPresent(billNo);
        Assert.That(isFound, Is.True, $"Bill {billNo} was not found in Accounting results.");

        return billNo;
    }
}
