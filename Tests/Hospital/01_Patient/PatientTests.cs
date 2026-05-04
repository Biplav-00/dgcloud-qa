using DGCloudTest.Utilities;
using DGCloudTest.Pages.Shared;
using DGCloudTest.Pages.Hospital.Patient;
using OpenQA.Selenium;
using DGCloudTest.Tests.Shared;
using NUnit.Framework;
using OpenQA.Selenium.Support.UI;

namespace DGCloudTest.Tests;

[TestFixture, Category("Patient")]
[AllureSuite("Hospital - Patient Module")]
public class A01_PatientTests : BaseTest
{
    private NavigationPage _navPage;
    private PatientPage _patientPage;
    private BillVerificationPage _billVerifyPage;

    [SetUp]
    public void TestSetup()
    {
        _navPage = new NavigationPage(Driver);
        _patientPage = new PatientPage(Driver);
        _billVerifyPage = new BillVerificationPage(Driver);
    }

    [Test, Order(1)]
    [Description("Full flow for Patient Entry, OPD Ticket selection, and Print Blank.")]
    public void VerifyPrintBlankFlow()
    {
        var (pid, billNo) = RegisterAndVerifyPatientFlow();
        Logger.Info($"[Test] Print Blank Flow & Bill {billNo} Verified Successfully for Patient {pid}.");
    }

    [Test, Order(2)]
    [Description("Full flow for Patient Entry, OPD Ticket selection, and Print Sticker.")]
    public void VerifyPrintStickerFlow()
    {
        string pid = RegisterNewPatient();
        _patientPage.ClickPrintSticker();
        _patientPage.HandlePrintWindow();

        string billNo = CaptureAndVerifyBillInternal(pid, _patientPage, _billVerifyPage);
        Logger.Info($"[Test] Print Sticker Flow & Bill {billNo} Verified Successfully.");
    }

    [Test, Order(3)]
    [Description("Full flow for Patient Entry, OPD Ticket selection, and Print And Make Bill.")]
    public void VerifyPrintAndMakeBillFlow()
    {
        string pid = RegisterNewPatient();
        _patientPage.ClickPrintAndMakeBill();

        string billNo = CaptureAndVerifyBillInternal(pid, _patientPage, _billVerifyPage);
        Logger.Info($"[Test] Print And Make Bill Flow & Bill {billNo} Verified Successfully.");
    }

    [Test, Order(4)]
    [Description("Register a patient, then verify Find Patient by PID loads the correct record.")]
    public void VerifyFindPatientByPid()
    {
        // 1. Register a new patient
        string pid = RegisterNewPatient();
        Logger.Info($"[Test] Patient registered with PID: {pid}. Now verifying Find by PID...");

        // 2. Navigate to a fresh Patient Entry page
        _navPage.NavigateToPatientEntry();

        // 3. Use Find Patient to search by PID
        _patientPage.OpenFindPatient();
        _patientPage.SearchAndSelectPatient(pid);

        // 4. Assert the patient name is populated on the form
        var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));
        var firstNameEl = wait.Until(d => {
            var el = d.FindElement(By.Id("txtFirstName"));
            return !string.IsNullOrEmpty(el.GetAttribute("value")) ? el : null;
        });
        
        string loadedName = firstNameEl?.GetAttribute("value") ?? "";
        Assert.That(loadedName, Is.Not.Empty, $"Patient first name should be populated after Find by PID {pid}.");
        Logger.Info($"[Test] Find by PID verified: Patient '{loadedName}' loaded for PID {pid}.");
    }

    private void ExecuteReusePatientFlow(string pid)
    {
        EnsureRole("Receptionist");
        _navPage.NavigateToPatientEntry();
        _patientPage.OpenFindPatient();
        _patientPage.SearchAndSelectPatient(pid);
        _patientPage.ClickAddPatientInfo();
        _patientPage.ConfigureTicket("Private OPD", "", ""); 
    }
}
