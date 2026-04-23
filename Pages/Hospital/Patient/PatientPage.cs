using OpenQA.Selenium;
using DGCloudTest.Utilities;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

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
        Driver.SafeSendKeys(_mobileInput, mobile);
        Driver.SafeSendKeys(_addressInput, address);
    }

    public void ClickAddPatientInfo()
    {
        var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(15));
        
        // Wait for any overlays to clear
        Driver.SmartWait(3);
        
        IWebElement? btn = null;
        try {
            // Priority: 1. Prescription link (#npe_stickerPrint a), 2. Prescription span, 3. Add button, 4. Any blue btn
            var anyBlueBtn = By.CssSelector("button.btn_blue, a.btn_blue, .btn_blue");
            btn = Driver.FindElements(_createPrescriptionBtn).FirstOrDefault(e => e.Displayed)
               ?? Driver.FindElements(_prescriptionSpanXPath).FirstOrDefault(e => e.Displayed)
               ?? Driver.FindElements(_addPatientInfoBtn).FirstOrDefault(e => e.Displayed)
               ?? Driver.FindElements(anyBlueBtn).FirstOrDefault(e => e.Displayed);
            
            if (btn == null) {
                Logger.Warn("[PatientPage] No obvious blue action button found. Waiting for any blue button...");
                btn = wait.Until(ExpectedConditions.ElementToBeClickable(anyBlueBtn));
            }
        } catch (Exception ex) {
            Logger.Error("[PatientPage] Error finding action button: " + ex.Message);
            throw;
        }

        string btnText = btn.Text;
        try {
            ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].scrollIntoView(true);", btn);
            btn.Click();
            Logger.Info($"[PatientPage] Clicked '{btnText}'.");
        } catch (Exception) {
            Logger.Warn($"[PatientPage] Normal click failed for '{btnText}', attempting JS click.");
            ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].click();", btn);
            Logger.Info($"[PatientPage] Clicked '{btnText}' via JS.");
        }
    }

    public void ConfigureTicket(string ticketType, string doctor, string serviceType)
    {
        var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(20));
        
        // Wait for OPD Popup to be visible AND for the input elements to be injected
        wait.Until(ExpectedConditions.ElementExists(_ticketTypeSelect));
        Logger.Info("[PatientPage] OPD Ticket Popup and Selectors visible.");

        IJavaScriptExecutor js = (IJavaScriptExecutor)Driver;
        Logger.Info($"[PatientPage] Configuring Ticket: Type='{ticketType}', Doctor='{doctor}', Service='{serviceType}'");

        try {
            // Select Ticket Type by Text (PatientStickerTitleID)
            if (!string.IsNullOrEmpty(ticketType)) {
                js.ExecuteScript($"var select = document.getElementById('PatientStickerTitleID'); var options = select.options; for (var i=0; i<options.length; i++) {{ if (options[i].text.trim() === '{ticketType}') {{ select.selectedIndex = i; break; }} }} $(select).trigger('change');");
                Logger.Info($"[PatientPage] Selected Ticket Type: {ticketType}");
            } else {
                js.ExecuteScript("var s = document.getElementById('PatientStickerTitleID'); s.selectedIndex = 1; $(s).trigger('change');");
            }
        } catch (Exception ex) { Logger.Warn("Warning TicketType: " + ex.Message); }

        Driver.SmartWait(1);

        try {
            // Select Doctor by Text
            if (!string.IsNullOrEmpty(doctor)) {
                js.ExecuteScript($"var select = document.getElementById('SelectPatientEntryDoctorName'); var options = select.options; for (var i=0; i<options.length; i++) {{ if (options[i].text.includes('{doctor}')) {{ select.selectedIndex = i; break; }} }} $(select).trigger('change');");
            } else {
                js.ExecuteScript("var d = document.getElementById('SelectPatientEntryDoctorName'); d.selectedIndex = 1; $(d).trigger('change');");
            }
            Logger.Info("[PatientPage] Selected Doctor.");
        } catch (Exception ex) { Logger.Warn("Warning Doctor: " + ex.Message); }

        Driver.SmartWait(1);

        try {
            // Select Service Type by Text
            if (!string.IsNullOrEmpty(serviceType)) {
                js.ExecuteScript($"var select = document.getElementById('ServiceTypeGP'); var options = select.options; for (var i=0; i<options.length; i++) {{ if (options[i].text.includes('{serviceType}')) {{ select.selectedIndex = i; break; }} }} $(select).trigger('change');");
            } else {
                js.ExecuteScript("var st = document.getElementById('ServiceTypeGP'); st.selectedIndex = 1; $(st).trigger('change');");
            }
            Logger.Info("[PatientPage] Selected Service Type.");
        } catch (Exception ex) { Logger.Warn("Warning ServiceType: " + ex.Message); }
        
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
        
        var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(30));
        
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
                throw new Exception("Billing tab not found after 30 seconds.");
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
        var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(30));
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

            // 5. Wait for the NEW invoice window/tab to open
            Logger.Info("[PatientPage] Waiting for invoice window...");
            string? invoiceHandle = wait.Until(d => {
                var currentHandles = d.WindowHandles;
                return currentHandles.FirstOrDefault(h => !existingHandles.Contains(h));
            });
            
            if (invoiceHandle != null)
            {
                Driver.SwitchTo().Window(invoiceHandle);
                Logger.Info($"[PatientPage] Switched to invoice window. URL: {Driver.Url}");
                
                // 6. Extract Bill No from page source or text
                try {
                    wait.Until(d => d.FindElement(By.TagName("body")).Displayed);
                } catch { Driver.SmartWait(2); }

                string pageSource = Driver.PageSource;
                var match = System.Text.RegularExpressions.Regex.Match(pageSource, @"Bill No:\s*([\w/]+)");
                if (match.Success)
                {
                    billNo = match.Groups[1].Value;
                    Logger.Info($"[PatientPage] SUCCESSFULLY CAPTURED BILL NO: {billNo}");
                }
                else
                {
                    try {
                        string bodyText = Driver.FindElement(By.TagName("body")).Text;
                        match = System.Text.RegularExpressions.Regex.Match(bodyText, @"Bill No:\s*([\w/]+)");
                        if (match.Success)
                        {
                            billNo = match.Groups[1].Value;
                            Logger.Info($"[PatientPage] SUCCESSFULLY CAPTURED BILL NO (from Text): {billNo}");
                        }
                    } catch { }
                }

                // Close invoice window and return to the billing tab
                Driver.Close();
                Driver.SwitchTo().Window(originalWindow);
                Logger.Info("[PatientPage] Returned to billing window.");
            }
        } catch (Exception ex) {
            Logger.Warn("[PatientPage] Error during bill capture: " + ex.Message);
        }

        return billNo;
    }

    public void HandlePrintWindow()
    {
        var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(15));
        var originalWindow = Driver.CurrentWindowHandle;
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
                            Driver.SmartWait(3);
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
                    Driver.SmartWait(2);
                }
            } catch { }
        }
    }
    
    public string GetPatientId()
    {
        Logger.Info("[PatientPage] Attempting to extract Patient ID (PID)...");
        var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(15));
        try {
            var element = wait.Until(d => d.FindElement(By.XPath("//*[contains(text(), 'PID No')]")));
            string text = element.Text; 
            // Matches 0003964-210426 format
            var match = System.Text.RegularExpressions.Regex.Match(text, @"PID No\s*:\s*([\w-]+)");
            if (match.Success) {
                string pid = match.Groups[1].Value;
                Logger.Info($"[PatientPage] Captured PID: {pid}");
                return pid;
            }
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

        var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));
        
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

        Driver.SmartWait(3); // Wait for search results to populate

        // 3. Click Select
        try {
            wait.Until(ExpectedConditions.ElementToBeClickable(_selectPatientBtn));
            Driver.SafeClick(_selectPatientBtn);
            Logger.Info("[PatientPage] Clicked 'Select' on patient record.");
        } catch (Exception ex) {
            Logger.Warn("[PatientPage] Failed to click 'Select' button: " + ex.Message);
            // Try JS click as fallback
            try {
                var btn = Driver.FindElement(_selectPatientBtn);
                ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].click();", btn);
                Logger.Info("[PatientPage] Clicked 'Select' via JS.");
            } catch { throw; }
        }

        // 4. Switch back to main content
        Driver.SwitchTo().DefaultContent();
        Logger.Info("[PatientPage] Switched back to main content.");
    }

    public string GetPatientIdFromBillingPage()
    {
        try {
            var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(15));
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
