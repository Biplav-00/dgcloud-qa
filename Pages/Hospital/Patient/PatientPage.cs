using OpenQA.Selenium;
using DGCloudTest.Utilities;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using DGCloudTest.Pages.Shared;

namespace DGCloudTest.Pages.Hospital.Patient;

public class PatientPage : BasePage
{
    public PatientPage(IWebDriver driver) : base(driver) { }

    // ── Patient Entry Locators ───────────────────────────────────────────
    private readonly By _firstNameInput   = By.Id("txtFirstName");
    private readonly By _lastNameInput    = By.Id("txtLastName");
    private readonly By _ageYearInput     = By.Id("txtYear");
    private readonly By _mobileInput      = By.CssSelector("input[name*='MobileNo']");
    private readonly By _addressInput     = By.Id("txtAddress");
    private readonly By _placeInput       = By.Id("txtPlace");
    private readonly By _addPatientInfoBtn = By.XPath("//button[contains(., 'Add Patient Info')]");
    private readonly By _createPrescriptionBtn = By.CssSelector("#npe_stickerPrint a.btn_blue");
    private readonly By _prescriptionSpanXPath = By.XPath("//span[contains(., 'Priscription') or contains(., 'Sticker')]");

    // ── OPD Ticket Popup (Modal on Main Page) ───────────────────────────
    private readonly By _ticketTypeSelect = By.Id("PatientStickerTitleID");
    private readonly By _doctorSelect     = By.Id("SelectPatientEntryDoctorName");
    private readonly By _serviceTypeSelect= By.Id("ServiceTypeGP");
    
    private readonly By _printBlankBtn    = By.CssSelector("a.btn_blue[onclick*='PrintBlankGP'], a.btn_blue[onclick*='PrintBlank']");
    private readonly By _printStickerBtn  = By.CssSelector("a.btn_orange[onclick*='PrintOPDSticker']");
    private readonly By _printAndMakeBillBtn = By.XPath("//a[contains(@class, 'btn_lime') and contains(@onclick, 'PrintAndMakeBill')]");
    
    // ── PID Extraction Locators ──────────────────────────────────────────
    private readonly By _patientPidHidden = By.Id("patientPID");
    private readonly By _patientPidLabel  = By.Id("lblPIDNo");
    
    // ── Billing Popup ────────────────────────────────────────────────────
    private readonly By _saveAndPrintBillBtn = By.Id("btnSaveAndPrintInvoice");
    private readonly By _confirmOkBtn        = By.Id("popup_ok");
    
    // ── Search Locators ──────────────────────────────────────────────────
    private readonly By _findPatientBtn      = By.CssSelector("a.btn_orange[onclick*='SearchPatient']");
    private readonly By _searchIframe        = By.Id("iFrameForm");
    private readonly By _pidSearchInput      = By.XPath("//input[contains(@id, 'PID') or contains(@name, 'PID')]"); 
    private readonly By _selectPatientBtn    = By.CssSelector("input.btnLoad[value='Select'], input[onclick*='setPatientID']");
    
    public void FillNewPatientForm(string firstName, string lastName, string age, string mobile, string address)
    {
        Driver.SafeSendKeys(_firstNameInput, firstName);
        Driver.SafeSendKeys(_lastNameInput, lastName);
        Driver.SafeSendKeys(_ageYearInput, age);
        
        // Mobile field uses an input mask (mskMobile) — Clear()+SendKeys breaks it.
        // Use JS to set the value directly and trigger validation events.
        var mobileEl = Driver.WaitUntilVisible(_mobileInput);
        ((IJavaScriptExecutor)Driver).ExecuteScript(
            "arguments[0].value = arguments[1]; " +
            "$(arguments[0]).trigger('change').trigger('blur');",
            mobileEl, mobile);
        mobileEl.SendKeys(Keys.Tab); 

        Driver.SafeSendKeys(_addressInput, address);
        
        // Fill Place/Tole if it exists
        try {
            Driver.SafeSendKeys(_placeInput, "Kathmandu"); 
        } catch { }
    }

    public void ClickAddPatientInfo()
    {
        Logger.Info("[PatientPage] Clicking 'Add Patient Info' immediately...");
        try {
            var btn = Driver.WaitUntilVisible(_addPatientInfoBtn, 4);
            ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].scrollIntoView(true);", btn);
            btn.Click();
        } catch {
            Logger.Warn("[PatientPage] Standard Add button not visible, trying JS fallback on any blue button.");
            var anyBlueBtn = By.CssSelector("button.btn_blue, a.btn_blue, .btn_blue");
            try {
                var btn = Driver.FindElement(anyBlueBtn);
                ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].click();", btn);
            } catch { throw; }
        }
    }

    public void ConfigureTicket(string ticketType, string doctor, string serviceType)
    {
        var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));
        Logger.Info("[PatientPage] Waiting for OPD Ticket Popup...");
        
        // 1. Wait for OPD Popup to be visible AND for the input elements to be injected
        try {
            wait.Until(d => {
                try {
                    var alert = d.SwitchTo().Alert();
                    Logger.Warn($"[PatientPage] Alert detected during ticket config: {alert.Text}");
                    alert.Accept();
                } catch (NoAlertPresentException) { }

                var elements = d.FindElements(_ticketTypeSelect);
                return elements.Count > 0 && elements.First().Displayed;
            });
        } catch (Exception ex) {
            Logger.Error($"[PatientPage] OPD Ticket Popup failed to appear: {ex.Message}");
            throw;
        }

        Logger.Info("[PatientPage] OPD Ticket Popup visible. Attempting to select ticket...");

        IJavaScriptExecutor js = (IJavaScriptExecutor)Driver;
        Logger.Info($"[PatientPage] Target: Type='{ticketType}', Doctor='{doctor}', Service='{serviceType}'");

        // 2. Selection Loop with Retry (some modals take time to populate via AJAX)
        bool success = false;
        for (int retry = 0; retry < 3; retry++)
        {
            try {
                js.ExecuteScript($@"
                    var ids = ['PatientStickerTitleID', 'PatientEntryOPDTicketType'];
                    var select = null;
                    for (var id of ids) {{
                        select = document.getElementById(id);
                        if (select) break;
                    }}
                    if (select && select.options.length > 1) {{
                        var options = select.options;
                        for (var i=0; i<options.length; i++) {{
                            if (options[i].text.trim().includes('{ticketType}')) {{
                                select.selectedIndex = i;
                                $(select).trigger('change');
                                return true;
                            }}
                        }}
                    }}
                    return false;");

                if (Driver.FindElements(_ticketTypeSelect).Count > 0) {
                    success = true;
                    Logger.Info($"[PatientPage] Selected Ticket Type: {ticketType}");
                    break;
                }
            } catch { /* ignore and retry */ }
            Driver.SmartWait(1);
        }

        if (!success) Logger.Warn($"[PatientPage] FAILED to select Ticket Type '{ticketType}' after retries.");

        // 3. Select Doctor and Service
        try {
            js.ExecuteScript("var d = document.getElementById('SelectPatientEntryDoctorName'); if(d) { d.selectedIndex = 1; $(d).trigger('change'); }");
            js.ExecuteScript("var st = document.getElementById('ServiceTypeGP'); if(st) { st.selectedIndex = 1; $(st).trigger('change'); }");
            Logger.Info("[PatientPage] Selected Doctor and Service Type.");
        } catch (Exception ex) { Logger.Warn("Warning Doctor/Service: " + ex.Message); }
        
        Driver.SmartWait(1);
    }

    public void ClickPrintBlank()
    {
        Driver.SafeClick(_printBlankBtn);
        Logger.Info("[PatientPage] Clicked 'Print Blank'.");
    }

    public void ClickPrintSticker()
    {
        Driver.SafeClick(_printStickerBtn);
        Logger.Info("[PatientPage] Clicked 'Print Sticker'.");
    }

    public void ClickPrintAndMakeBill()
    {
        string originalWindow = Driver.CurrentWindowHandle;
        Logger.Info("[PatientPage] Clicked 'Print And Make Bill'. Starting tab management...");
        Driver.SafeClick(_printAndMakeBillBtn);
        
        var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(4));
        
        try {
            // Wait for and switch to the Billing Tab, closing any sticker windows along the way
            bool foundBilling = wait.Until(d => {
                var handles = d.WindowHandles;
                foreach (var handle in handles)
                {
                    if (handle == originalWindow) continue;
                    
                    try {
                        d.SwitchTo().Window(handle);
                        string url = d.Url;
                        
                        // If it's the sticker print window, close it
                        if (url.Contains("print") || url.Contains("about:blank"))
                        {
                            Logger.Info("[PatientPage] Closing Sticker window...");
                            d.Close();
                            d.SwitchTo().Window(originalWindow);
                            return false; 
                        }
                        
                        // If it's the billing tab, we've found our target
                        if (url.Contains("/Cashier/InvoiceOPD") || url.Contains("/Patient/BillingEntry"))
                        {
                            return true;
                        }
                    } catch { continue; }
                }
                return false;
            });

            if (foundBilling) {
                Logger.Info($"[PatientPage] Switched to Billing Tab. URL: {Driver.Url}");
                // Extra wait for the billing form to be interactive
                wait.Until(d => d.FindElements(_saveAndPrintBillBtn).Count > 0);
            } else {
                throw new Exception("Billing tab not found after 4 seconds.");
            }

        } catch (Exception ex) {
            Logger.Error("[PatientPage] Failed to handle windows for Print and Make Bill: " + ex.Message);
            Driver.SwitchTo().Window(originalWindow);
            throw;
        }
    }

    public string ClickSaveAndPrintBill()
    {
        Logger.Info("[PatientPage] Preparing to Save and Print Bill...");
        var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(4));
        string billNo = string.Empty;
        
        // 1. Wait for any 'Loading' indicators to disappear
        try {
            wait.Until(d => {
                var loaders = d.FindElements(By.XPath("//*[contains(text(), 'Loading')]"));
                return loaders.All(l => !l.Displayed);
            });
            Logger.Info("[PatientPage] Loading indicators cleared.");
        } catch (Exception) { }

        // 2. Wait for Patient Name/Details to be populated (usually has PID No)
        try {
            wait.Until(d => d.FindElements(By.XPath("//*[contains(text(), 'PID No')]")).Any(e => e.Displayed));
            
            // Also wait for the hidden patient search input to be populated (prevents "Please choose patient" alert)
            try {
                wait.Until(d => {
                    var val = d.FindElement(By.Id("invoiceItem")).GetAttribute("value");
                    return !string.IsNullOrEmpty(val);
                });
            } catch { /* Fallback if ID is different, but log it */ 
                Logger.Warn("[PatientPage] invoiceItem value not detected, proceeding anyway...");
            }
            
            Logger.Info("[PatientPage] Patient details loaded on billing page.");
        } catch (Exception) {
            Logger.Warn("[PatientPage] WARNING: Patient details (PID No) not detected before clicking save.");
        }

        // 3. Find and click the button
        IWebElement? btn = null;
        try {
            btn = wait.Until(d => {
                var elements = d.FindElements(_saveAndPrintBillBtn);
                return elements.FirstOrDefault(e => e.Displayed && e.Enabled);
            });
            
            if (btn != null) {
                ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].scrollIntoView(true);", btn);
                Driver.SmartWait(1);
                btn.Click();
                Logger.Info("[PatientPage] Clicked 'Save and Print Bill'.");

                // Check for immediate validation alerts (e.g. "Please choose patient")
                try {
                    var alert = Driver.SwitchTo().Alert();
                    string alertText = alert.Text;
                    Logger.Warn($"[PatientPage] Validation alert detected: {alertText}");
                    alert.Accept();
                    throw new Exception($"Billing validation failed: {alertText}");
                } catch (NoAlertPresentException) { /* Good, no alert */ }
            }
        } catch (Exception ex) {
            Logger.Warn("[PatientPage] Failed to click 'Save and Print Bill' button: " + ex.Message);
            throw;
        }

        // 4. Handle confirmation popup (jConfirm)
        try {
            var okBtn = wait.Until(ExpectedConditions.ElementToBeClickable(_confirmOkBtn));
            
            // Capture currently open handles before clicking OK
            var existingHandles = Driver.WindowHandles;
            var originalWindow = Driver.CurrentWindowHandle;
            
            okBtn.Click(); 
            Logger.Info("[PatientPage] Confirmed Save and Print (clicked OK).");

            // 5. Wait for the NEW invoice window/tab to open (Reduce timeout to 3s as requested)
            Logger.Info("[PatientPage] Waiting for invoice window (3s timeout)...");
            var quickWait = new WebDriverWait(Driver, TimeSpan.FromSeconds(3));
            string? capturedBillNo = quickWait.Until(d => {
                var currentHandles = d.WindowHandles;
                var newHandles = currentHandles.Where(h => !existingHandles.Contains(h)).ToList();
                
                foreach (var handle in newHandles)
                {
                    try {
                        d.SwitchTo().Window(handle);
                        string source = d.PageSource;
                        // Matches "Bill No: OPD/123/456" or "Bill No : OPD/123/456"
                        var match = System.Text.RegularExpressions.Regex.Match(source, @"Bill No\s*[:\-]\s*([\w/]+)", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                        if (match.Success) {
                            billNo = match.Groups[1].Value;
                            return handle;
                        }
                        
                        string bodyText = d.FindElement(By.TagName("body")).Text;
                        match = System.Text.RegularExpressions.Regex.Match(bodyText, @"Bill No\s*[:\-]\s*([\w/]+)", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                        if (match.Success) {
                            billNo = match.Groups[1].Value;
                            return handle;
                        }
                    } catch { }
                }
                return null;
            });
            
            if (capturedBillNo != null)
            {
                Logger.Info($"[PatientPage] SUCCESSFULLY CAPTURED BILL NO: {billNo} from window {capturedBillNo}");
                // Close invoice window and return to the billing tab
                Driver.Close();
                Driver.SwitchTo().Window(originalWindow);
                Logger.Info("[PatientPage] Returned to billing window.");
            }
            else {
                Logger.Warn("[PatientPage] Could not find Bill No in any new window.");
            }
        } catch (Exception ex) {
            Logger.Warn("[PatientPage] Error during bill capture: " + ex.Message);
        }

        return billNo;
    }

    public void HandlePrintWindow()
    {
        var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(6));
        string originalWindow;
        try { 
            originalWindow = Driver.CurrentWindowHandle; 
        } catch { 
            Logger.Warn("[PatientPage] Could not get current window handle.");
            return; 
        }
        bool isLocal = Environment.GetEnvironmentVariable("IS_LOCAL_SETUP")?.ToLower() == "true";

        try
        {
            // 1. Wait for at least one new window to appear
            wait.Until(d => d.WindowHandles.Count > 1);
            
            // 2. Iterate through all handles and close everything that isn't the original
            var allHandles = Driver.WindowHandles;
            foreach (var handle in allHandles) {
                if (handle != originalWindow) {
                    try {
                        Driver.SwitchTo().Window(handle);
                        Logger.Info($"[PatientPage] Handling/Closing secondary window: {Driver.Url}");
                        
                        if (isLocal) {
                            Driver.SmartWait(1);
                        }

                        // Force close the window
                        try {
                            ((IJavaScriptExecutor)Driver).ExecuteScript("window.close();");
                        } catch {
                            try { Driver.Close(); } catch { }
                        }
                    } catch (Exception ex) {
                        Logger.Warn($"[PatientPage] Could not switch to or close window: {ex.Message}");
                    }
                }
            }
        }
        catch (WebDriverTimeoutException) {
            Logger.Warn("[PatientPage] No secondary window appeared within timeout.");
        }
        catch (Exception ex) {
            Logger.Warn($"[PatientPage] Error during window handling: {ex.Message}");
        }
        finally {
            try {
                Driver.SwitchTo().Window(originalWindow);
                Logger.Info("[PatientPage] Focus returned to main window.");
                
                // If the main window redirected to an invoice, go back
                string currentUrl = Driver.Url;
                if (currentUrl.Contains("Invoice") || currentUrl.Contains("Cashier")) {
                    Logger.Warn($"[PatientPage] Main window redirected to {currentUrl}. Navigating back.");
                    Driver.Navigate().Back();
                    Driver.SmartWait(1);
                }
            } catch { }
        }
    }
    
    public string GetPatientId()
    {
        Logger.Info("[PatientPage] Attempting to extract Patient ID (PID)...");
        var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(4));
        try {
            // 1. Check for any unexpected alerts first
            try {
                var alert = Driver.SwitchTo().Alert();
                string alertText = alert.Text;
                Logger.Warn($"[PatientPage] Unexpected alert detected: {alertText}");
                alert.Accept();
                if (alertText.Contains("Unable to Update")) return string.Empty;
            } catch (NoAlertPresentException) { /* No alert, continue */ }

            // 2. Wait for the PID to be present and non-empty
            return wait.Until(d => {
                string? pid = null;
                
                // Try hidden input first (value attribute)
                var hiddenElements = d.FindElements(_patientPidHidden);
                if (hiddenElements.Any()) {
                    pid = hiddenElements.First().GetAttribute("value");
                }
                
                // If empty, try the label span (text)
                if (string.IsNullOrEmpty(pid) || pid == "0") {
                    var labelElements = d.FindElements(_patientPidLabel);
                    if (labelElements.Any()) {
                        pid = labelElements.First().Text;
                    }
                }

                // Fallback: search by text "PID No"
                if (string.IsNullOrEmpty(pid) || pid == "0") {
                    var elements = d.FindElements(By.XPath("//*[contains(text(), 'PID No')]"));
                    foreach (var el in elements) {
                        var match = System.Text.RegularExpressions.Regex.Match(el.Text, @"PID No\s*:\s*([\w-]+)");
                        if (match.Success) {
                            pid = match.Groups[1].Value;
                            break;
                        }
                    }
                }

                if (!string.IsNullOrEmpty(pid) && pid.Trim() != "0") {
                    Logger.Info($"[PatientPage] Captured PID: {pid}");
                    return pid;
                }
                return null;
            });
        } catch (Exception ex) {
            Logger.Warn("[PatientPage] Could not extract PID: " + ex.Message);
        }
        return string.Empty;
    }

    public void OpenFindPatient()
    {
        Driver.SafeClick(_findPatientBtn);
        Logger.Info("[PatientPage] Opened 'Find Patient' modal.");
    }

    public void SearchAndSelectPatient(string fullPid)
    {
        // Extract the numeric part (e.g., 3964 from 0003964-210426)
        string numericPid = fullPid.Split('-')[0].TrimStart('0');
        Logger.Info($"[PatientPage] Searching for Patient PID: {numericPid} (Original: {fullPid})");

        var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(4));
        
        // 1. Switch to the Search Iframe
        wait.Until(ExpectedConditions.FrameToBeAvailableAndSwitchToIt(_searchIframe));
        Logger.Info("[PatientPage] Switched to Search Iframe.");

        // 2. Enter numeric PID and hit Enter
        IWebElement? input = null;
        try {
            input = wait.Until(ExpectedConditions.ElementIsVisible(_pidSearchInput));
            input.Clear();
            input.SendKeys(numericPid + Keys.Enter);
            Logger.Info("[PatientPage] Entered PID and searched.");
        } catch (Exception ex) {
            Logger.Warn("[PatientPage] Failed to find or interact with PID input: " + ex.Message);
            // Try fallback: find any input that looks like a search box in the frame
            input = Driver.FindElements(By.TagName("input")).FirstOrDefault(e => e.Displayed);
            input?.SendKeys(numericPid + Keys.Enter);
        }

        Driver.SmartWait(2); // Wait for search results to populate

        // 3. Click Select
        try {
            var selectBtn = wait.Until(ExpectedConditions.ElementToBeClickable(_selectPatientBtn));
            ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].click();", selectBtn);
            Logger.Info("[PatientPage] Clicked 'Select' on patient record (via JS).");
        } catch (Exception ex) {
            Logger.Warn("[PatientPage] Failed to click 'Select' button: " + ex.Message);
            throw;
        }

        // 4. Switch back to main content and wait for the UI to update
        Driver.SwitchTo().DefaultContent();
        Driver.SmartWait(2); 
        Logger.Info("[PatientPage] Switched back to main content and waited for refresh.");
    }

    public string GetPatientIdFromBillingPage()
    {
        try {
            var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(4));
            var pidElement = wait.Until(d => d.FindElement(By.XPath("//*[contains(text(), 'PID No')]")));
            string text = pidElement.Text;
            // Format is usually "PID No : 0004061-230426"
            var match = System.Text.RegularExpressions.Regex.Match(text, @"PID No\s*:\s*([\w-]+)");
            if (match.Success) return match.Groups[1].Value;
        } catch (Exception ex) {
            Logger.Warn("[PatientPage] Could not extract PID from billing page: " + ex.Message);
        }
        return string.Empty;
    }
}
