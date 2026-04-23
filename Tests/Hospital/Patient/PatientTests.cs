using DGCloudTest.Utilities;
using DGCloudTest.Pages;
using DGCloudTest.Pages.Hospital.Patient;
using OpenQA.Selenium;

namespace DGCloudTest.Tests.Hospital.Patient;

[AllureSuite("Hospital - Patient Module")]
[NonParallelizable]
public class PatientTests : BaseTest
{
    private NavigationPage _navPage;
    private PatientPage _patientPage;
    private BillVerificationPage _billVerifyPage;
    private static string? _sharedPatientId;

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
        if (!string.IsNullOrEmpty(_sharedPatientId)) {
            ExecuteReusePatientFlow(_sharedPatientId);
        } else {
            ExecutePatientRegistrationFlow();
        }
        
        _patientPage.ClickPrintBlank();
        _patientPage.HandlePrintWindow();

        if (string.IsNullOrEmpty(_sharedPatientId)) {
            _sharedPatientId = _patientPage.GetPatientId();
        }

        // 1. Save and Capture Bill
        string billNo = _patientPage.ClickSaveAndPrintBill();
        Assert.That(billNo, Is.Not.Null.And.Not.Empty, "Bill No should be captured.");

        // 2. Verify
        _billVerifyPage.NavigateTo();
        _billVerifyPage.SearchByPatientId(_sharedPatientId);
        Assert.That(_billVerifyPage.IsBillPresent(billNo), Is.True);
        
        Logger.Info($"[Test] Print Blank Flow & Bill {billNo} Verified Successfully.");
    }

    [Test, Order(2)]
    [Description("Full flow for Patient Entry, OPD Ticket selection, and Print Sticker.")]
    public void VerifyPrintStickerFlow()
    {
        if (!string.IsNullOrEmpty(_sharedPatientId)) {
            ExecuteReusePatientFlow(_sharedPatientId);
        } else {
            ExecutePatientRegistrationFlow();
        }
        
        _patientPage.ClickPrintSticker();
        _patientPage.HandlePrintWindow();

        if (string.IsNullOrEmpty(_sharedPatientId)) {
            _sharedPatientId = _patientPage.GetPatientId();
        }

        // 1. Save and Capture Bill
        string billNo = _patientPage.ClickSaveAndPrintBill();
        Assert.That(billNo, Is.Not.Null.And.Not.Empty, "Bill No should be captured.");

        // 2. Verify
        _billVerifyPage.NavigateTo();
        _billVerifyPage.SearchByPatientId(_sharedPatientId);
        Assert.That(_billVerifyPage.IsBillPresent(billNo), Is.True);
        
        Logger.Info($"[Test] Print Sticker Flow & Bill {billNo} Verified Successfully.");
    }

    [Test, Order(3)]
    [Description("Full flow for Patient Entry, OPD Ticket selection, and Print And Make Bill.")]
    public void VerifyPrintAndMakeBillFlow()
    {
        if (!string.IsNullOrEmpty(_sharedPatientId)) {
            ExecuteReusePatientFlow(_sharedPatientId);
        } else {
            ExecutePatientRegistrationFlow();
        }
        
        // 1. Click Print and Make Bill (Page object now handles sticker window and tab switching)
        _patientPage.ClickPrintAndMakeBill();

        // Capture the PID from the billing page if we don't have it yet
        if (string.IsNullOrEmpty(_sharedPatientId)) {
            _sharedPatientId = _patientPage.GetPatientIdFromBillingPage();
            Logger.Info($"[Test] Captured PID from Billing Page: {_sharedPatientId}");
        }

        // 2. Save and Capture Bill (Now on the new billing tab)
        string billNo = _patientPage.ClickSaveAndPrintBill();
        Assert.That(billNo, Is.Not.Null.And.Not.Empty, "Bill No should be captured.");

        // 3. Verify in Accounting
        _billVerifyPage.NavigateTo();
        _billVerifyPage.SearchByPatientId(_sharedPatientId);
        Assert.That(_billVerifyPage.IsBillPresent(billNo), Is.True);
        
        Logger.Info($"[Test] Print And Make Bill Flow & Bill {billNo} Verified Successfully.");
    }

    private void ExecutePatientRegistrationFlow()
    {
        // 1. Authenticate and change to target role via Environment configs
        LoginAndSwitchRole("Receptionist");

        // 2. Navigate to Patient Entry
        _navPage.NavigateToPatientEntry();

        // 3. Generate fake data using Bogus
        var faker = new Bogus.Faker();
        string firstName = faker.Name.FirstName();
        string lastName = faker.Name.LastName();
        string age = faker.Random.Number(1, 99).ToString();
        // Generating a 10-digit mobile number format
        string mobile = faker.Phone.PhoneNumber("##########");
        string address = faker.Address.City();

        Logger.Info($"[PatientTest] Generated Fake Patient - Name: {firstName} {lastName}, Age: {age}, Mobile: {mobile}, Addr: {address}");

        // 4. Fill Patient Form
        _patientPage.FillNewPatientForm(firstName, lastName, age, mobile, address);

        // 5. Add Patient and Configure Ticket
        _patientPage.ClickAddPatientInfo();
        
        // 6. Wait for and configure ticket (selecting options as requested)
        _patientPage.ConfigureTicket("Private OPD", "", ""); 
    }

    private void ExecuteReusePatientFlow(string pid)
    {
        // 1. Authenticate and change to target role
        LoginAndSwitchRole("Receptionist");

        // 2. Navigate to Patient Entry
        _navPage.NavigateToPatientEntry();

        // 3. Open Find Patient and Select
        _patientPage.OpenFindPatient();
        _patientPage.SearchAndSelectPatient(pid);

        // 4. Click Add Patient Info to open the ticket modal for the existing patient
        _patientPage.ClickAddPatientInfo();

        // 5. Configure ticket
        _patientPage.ConfigureTicket("General", "", "");
    }
}
