using DGCloudTest.Utilities;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace DGCloudTest.Pages.Hospital.Patient;

public class BillVerificationPage
{
    private readonly IWebDriver Driver;
    private readonly WebDriverWait Wait;

    private readonly By _patientIdInput = By.Id("txtPatientId"); // Guessing ID based on pattern, will verify
    private readonly By _billTable = By.Id("tblBillList"); // Guessing table ID

    public BillVerificationPage(IWebDriver driver)
    {
        Driver = driver;
        Wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(20));
    }

    public void NavigateTo()
    {
        string baseUrl = Environment.GetEnvironmentVariable("APP_BASE_URL")!;
        Driver.Navigate().GoToUrl($"{baseUrl}/DTRG.Modules.Account/BillByPatient");
        Logger.Info("[BillVerify] Navigated to Bill By Patient page.");
    }

    public void SearchByPatientId(string fullPid)
    {
        string numericPid = fullPid.Split('-')[0].TrimStart('0');
        Logger.Info($"[BillVerify] Searching for bills for Patient ID: {fullPid} / {numericPid}");
        
        IWebElement input = Wait.Until(ExpectedConditions.ElementIsVisible(By.Id("invoiceItem")));
        
        // Try searching with Full PID first, then Numeric
        string[] searchTerms = { fullPid, numericPid };
        
        foreach (var term in searchTerms)
        {
            input.Clear();
            input.SendKeys(term);
            Driver.SmartWait(2);
            
            // Try to click an autocomplete item if it appears
            try {
                var autocompleteItem = Driver.FindElements(By.CssSelector(".ui-menu-item, .ui-autocomplete-item, .autocomplete-result")).FirstOrDefault(e => e.Displayed);
                if (autocompleteItem != null) {
                    autocompleteItem.Click();
                    Logger.Info($"[BillVerify] Selected patient from dropdown for term: {term}");
                } else {
                    input.SendKeys(Keys.Enter);
                }
            } catch {
                input.SendKeys(Keys.Enter);
            }
            
            Driver.SmartWait(5);
            
            // Check if results appeared (look for any 'OPD' or 'Bill No')
            if (Driver.PageSource.Contains("OPD") || Driver.PageSource.Contains("Bill No"))
            {
                Logger.Info("[BillVerify] Results detected on page.");
                return;
            }
        }
    }

    public bool IsBillPresent(string billNo)
    {
        Logger.Info($"[BillVerify] Parsing and searching for exact match of Bill: {billNo}");
        
        // 1. Parse components (e.g., OPD/1979/2082/83 -> Type: OPD, No: 1979)
        string[] parts = billNo.Split('/');
        if (parts.Length < 2) {
            Logger.Error($"[BillVerify] Invalid bill number format for parsing: {billNo}");
            return false;
        }
        
        string billType   = parts[0];     // "OPD"
        string sequenceNo = parts[1];     // "1979"
        
        Logger.Info($"[BillVerify] Searching for visible match: No='{sequenceNo}', Type='{billType}'");

        var verifyWait = new WebDriverWait(Driver, TimeSpan.FromSeconds(20));
        try {
            var element = verifyWait.Until(d => {
                // XPath matches what you see on the screen:
                // Column 3: Bill No (e.g. 1979)
                // Column 4: Type (e.g. OPD)
                var xpath = $"//table[@id='tableBillSummary']//tr[" +
                            $"td[3][normalize-space()='{sequenceNo}'] and " +
                            $"td[4][normalize-space()='{billType}']]";
                
                var results = d.FindElements(By.XPath(xpath));
                return results.FirstOrDefault(r => r.Displayed);
            });
            
            if (element != null) {
                Logger.Info($"[BillVerify] SUCCESS: Found exact match for Bill {sequenceNo} [{billType}] in the list.");
                
                // Click the Patient Name link (blueboldlink) to open detail view
                try {
                    var previewLink = element.FindElement(By.ClassName("blueboldlink"));
                    Logger.Info("[BillVerify] Clicking Patient Name link for detail view...");
                    Driver.SafeClick(previewLink);
                    
                    // Wait a moment for the preview modal/window to appear
                    Driver.SmartWait(5);
                } catch (Exception ex) {
                    Logger.Warn("[BillVerify] Could not click preview link: " + ex.Message);
                }
                
                return true;
            }
        } catch {
            Logger.Error($"[BillVerify] Bill row NOT found for No: {sequenceNo}, Type: {billType} after 20s.");
        }
        return false;
    }
}
