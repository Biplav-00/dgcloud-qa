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
        Wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));
    }

    public void NavigateTo()
    {
        Driver.Navigate().GoToUrl($"{Config.AppBaseUrl}/DTRG.Modules.Account/BillByPatient");
        Logger.Info("[BillVerify] Navigated to Bill By Patient page.");
    }

    public void SearchByPatientId(string fullPid)
    {
        string numericPid = fullPid.Split('-')[0].TrimStart('0');
        Logger.Info($"[BillVerify] Searching for bills for Patient ID: {fullPid} / {numericPid}");
        
        IWebElement input = Wait.Until(ExpectedConditions.ElementIsVisible(By.Id("invoiceItem")));
        
        // Capture old table content if it exists to detect refresh
        string oldTableContent = "";
        try { oldTableContent = Driver.FindElement(By.Id("tableBillSummary")).Text; } catch { }

        // Try searching with Full PID first, then Numeric
        string[] searchTerms = { fullPid, numericPid };
        
        foreach (var term in searchTerms)
        {
            input.Clear();
            input.SendKeys(term);
            Driver.SmartWait(1);
            
            try {
                var autocompleteItem = Driver.FindElements(By.CssSelector(".ui-menu-item")).FirstOrDefault(e => e.Displayed);
                if (autocompleteItem != null) {
                    autocompleteItem.Click();
                } else {
                    input.SendKeys(Keys.Enter);
                }
            } catch {
                input.SendKeys(Keys.Enter);
            }
            
            // Wait for table to refresh (Increase to 10s for parallel stability)
            var searchWait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));
            try {
                searchWait.Until(d => {
                    var table = d.FindElements(By.Id("tableBillSummary")).FirstOrDefault();
                    if (table == null) return false;
                    string content = table.Text;
                    // Ensure the content actually looks like a bill list
                    return (content != oldTableContent && content.Contains("OPD")) || content.Contains(numericPid);
                });
                Logger.Info("[BillVerify] Search results refreshed.");
                return;
            } catch { continue; }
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
        
        var verifyWait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));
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
                    Driver.SmartWait(2);
                } catch (Exception ex) {
                    Logger.Warn("[BillVerify] Could not click preview link: " + ex.Message);
                }
                
                return true;
            }
        } catch {
            Logger.Error($"[BillVerify] Bill row NOT found for No: {sequenceNo}, Type: {billType} after 4s.");
        }
        return false;
    }

    public string GetLatestBillNo()
    {
        Logger.Info("[BillVerify] Attempting to extract latest Bill No from results table...");
        try {
            var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));
            var row = wait.Until(d => {
                var rows = d.FindElements(By.XPath("//table[@id='tableBillSummary']//tr[td]"));
                foreach (var r in rows) {
                    var no = r.FindElement(By.XPath("td[3]")).Text.Trim();
                    var type = r.FindElement(By.XPath("td[4]")).Text.Trim();
                    if (!string.IsNullOrEmpty(no) && !no.Contains("0.00") && !string.IsNullOrEmpty(type)) {
                        return r;
                    }
                }
                return null;
            });

            if (row != null) {
                var noCell = row.FindElement(By.XPath("td[3]"));
                var typeCell = row.FindElement(By.XPath("td[4]"));
                string billNo = $"{typeCell.Text.Trim()}/{noCell.Text.Trim()}";
                Logger.Info($"[BillVerify] Captured latest Bill No from table: {billNo}");
                return billNo;
            }
        } catch (Exception ex) {
            Logger.Warn("[BillVerify] Could not extract latest bill no: " + ex.Message);
        }
        return string.Empty;
    }
}
