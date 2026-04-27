using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using DGCloudTest.Utilities;
using DGCloudTest.Pages.Shared;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DGCloudTest.Pages.Hospital.Doctor
{
    public class DoctorPrescriptionPage : BasePage
    {

        // Locators
        private readonly By _searchBox = By.Id("inputSearch");
        private readonly By _patientRows = By.CssSelector("#dyntable tbody tr");

        // Prescription Form Locators
        private readonly By _complainSelect = By.Id("selectComplains");
        private readonly By _heightInput = By.Id("Height");
        private readonly By _weightInput = By.Id("Weight");
        private readonly By _tempInput = By.Id("Temperature");
        private readonly By _bpInput = By.Id("Bloodpressure");
        private readonly By _pulseInput = By.Id("PulseRate");
        private readonly By _respInput = By.Id("RespRate");
        private readonly By _spo2Input = By.Id("SGO2");
        
        private readonly By _drugSelect = By.Id("TreatmentDrugID");
        private readonly By _addDrugBtn = By.CssSelector(".addMedicieRow .btn_add");
        private readonly By _saveGPBtn = By.Id("btnGPSave"); // Need to check actual ID for save

        public DoctorPrescriptionPage(IWebDriver driver) : base(driver) { }

        public void NavigateToGeneralPrescription()
        {
            string targetUrl = $"{Config.AppBaseUrl}/DTRG.Modules.OPD/GeneralPriscription/GeneralPriscription";
            Logger.Info($"Navigating to Doctor General Prescription: {targetUrl}");
            Driver.Navigate().GoToUrl(targetUrl);
        }

        public void SearchPatient(string patientInfo)
        {
            Logger.Info($"[DoctorPage] Searching for patient: {patientInfo}");
            Driver.WaitUntilClickable(_searchBox);
            var searchInput = Driver.FindElement(_searchBox);
            searchInput.Clear();
            searchInput.SendKeys(patientInfo);
            // Give a small delay for the client-side filter to apply
            Driver.SmartWait(1);
        }

        public string GetFirstAvailablePid()
        {
            Logger.Info("[DoctorPage] Checking for available patients in the list...");
            try {
                Driver.WaitUntilVisible(_patientRows, 2);
                var rows = Driver.FindElements(_patientRows);
                
                // Filter out "No data available" rows
                var firstValidRow = rows.FirstOrDefault(r => !r.Text.Contains("No data") && !string.IsNullOrWhiteSpace(r.Text));
                
                if (firstValidRow != null) {
                    // Extract PID - usually the first column or contains a hyphenated number
                    string rowText = firstValidRow.Text;
                    Logger.Info($"[DoctorPage] Found existing patient row: {rowText}");
                    
                    // In this ERP, PID is often the first visible text like 0001234-270426
                    var words = rowText.Split(new[] { ' ', '\t', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                    string pid = words.FirstOrDefault(w => w.Contains("-")) ?? words.FirstOrDefault();
                    
                    Logger.Info($"[DoctorPage] Using existing PID: {pid}");
                    return pid;
                }
            } catch { }
            
            Logger.Warn("[DoctorPage] No patients available in the list.");
            return string.Empty;
        }

        public void ViewPrescriptionByPid(string pid)
        {
            Logger.Info($"[DoctorPage] Attempting to click 'View' for PID: {pid}");
            
            Driver.WaitUntilVisible(_patientRows);
            var rows = Driver.FindElements(_patientRows);
            IWebElement targetRow = rows.FirstOrDefault(r => r.Text.Contains(pid));

            if (targetRow != null)
            {
                var viewButton = targetRow.FindElement(By.ClassName("btn_npe_bcScanGP"));
                Logger.Info($"[DoctorPage] Found row for {pid}. Clicking 'View'...");
                Driver.SafeClick(viewButton);
                // Wait for the modal/form to load
                Driver.WaitUntilVisible(By.Id("fmGPAddEdit"));
            }
            else
            {
                throw new NoSuchElementException($"Could not find a patient row containing PID: {pid}");
            }
        }

        public void FillComplains(string complain)
        {
            Logger.Info($"[DoctorPage] Adding complain: {complain}");
            var select2Container = Driver.FindElement(By.CssSelector(".select2-container[aria-owns*='selectComplains'], #select2-selectComplains-container"));
            Driver.SafeClick(select2Container);
            
            var searchField = Driver.WaitUntilVisible(By.ClassName("select2-search__field"));
            searchField.SendKeys(complain);
            Driver.SmartWait(1);
            searchField.SendKeys(Keys.Enter);
        }

        public void FillVitals(string height, string weight, string temp)
        {
            Logger.Info($"[DoctorPage] Filling Vitals: H={height}, W={weight}, T={temp}");
            Driver.SafeSendKeys(_heightInput, height);
            Driver.SafeSendKeys(_weightInput, weight);
            Driver.SafeSendKeys(_tempInput, temp);
        }

        public void SwitchToTab(string tabHref)
        {
            Logger.Info($"[DoctorPage] Switching to tab: {tabHref}");
            var tab = Driver.FindElement(By.CssSelector($".gpHornav a[href='{tabHref}']"));
            Driver.SafeClick(tab);
            Driver.SmartWait(1);
        }

        public void SetTinyMceContent(string editorId, string content)
        {
            Logger.Info($"[DoctorPage] Setting TinyMCE content for {editorId}");
            var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(5));
            try {
                // Wait for TinyMCE and the specific instance to be ready
                wait.Until(d => (bool)((IJavaScriptExecutor)d).ExecuteScript($"return typeof tinyMCE !== 'undefined' && tinyMCE.get('{editorId}') !== null;"));
                string escaped = content.Replace("'", "\\'").Replace("\n", "<br>");
                ((IJavaScriptExecutor)Driver).ExecuteScript($"tinyMCE.get('{editorId}').setContent('{escaped}');");
            } catch (Exception ex) {
                Logger.Warn($"[DoctorPage] TinyMCE {editorId} not ready or failed: {ex.Message}");
            }
        }

        public void SetListContent(string editorId, List<string> items)
        {
            string html = "<ol>";
            foreach (var item in items) html += $"<li>{item}</li>";
            html += "</ol>";
            SetTinyMceContent(editorId, html);
        }

        public void AddTreatmentDrug(string drugName)
        {
            Logger.Info($"[DoctorPage] Adding drug: {drugName}");
            var select2Container = Driver.FindElement(By.Id("select2-TreatmentDrugID-container"));
            Driver.SafeClick(select2Container);

            var searchField = Driver.WaitUntilVisible(By.ClassName("select2-search__field"));
            searchField.SendKeys(drugName);
            Driver.SmartWait(1);
            searchField.SendKeys(Keys.Enter);

            Driver.SafeClick(_addDrugBtn);
            Logger.Info("[DoctorPage] Drug added to list.");
        }

        public void AddInvestigation(string searchTerm, string matchName = null)
        {
            string selectText = matchName ?? searchTerm;
            Logger.Info($"[DoctorPage] Adding investigation: Search='{searchTerm}', Select='{selectText}'");
            var searchInput = Driver.FindElement(By.CssSelector("#investigations input, #gpInvContentwrapper input"));
            
            // Clear and type - system might be slow, so we type and wait
            searchInput.Clear();
            searchInput.SendKeys(searchTerm);
            Logger.Info($"[DoctorPage] Typed {searchTerm}, waiting 5s for results tree...");
            Driver.SmartWait(5); // Increased wait for results tree to update
            
            // Find the check span for the specific test in aciTree
            try {
                // The aciTree structure: label > (span.aciTreeCheck, span.aciTreeText)
                string lowerMatch = selectText.ToLower().Replace(" ", "");
                var xpath = $"//div[@id='gplabtree']//span[contains(@class, 'aciTreeText') and translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ ', 'abcdefghijklmnopqrstuvwxyz') = '{lowerMatch}']/preceding-sibling::span[contains(@class, 'aciTreeCheck')]" +
                            $"| //div[@id='gplabtree']//span[contains(@class, 'aciTreeText') and contains(translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ ', 'abcdefghijklmnopqrstuvwxyz'), '{lowerMatch}')]/preceding-sibling::span[contains(@class, 'aciTreeCheck')]";
                
                var checkSpan = Driver.WaitUntilVisible(By.XPath(xpath), 5);
                
                // Find the parent line to check if it is already checked
                var treeItem = checkSpan.FindElement(By.XPath("./ancestor::div[@role='treeitem']"));
                string ariaChecked = treeItem.GetAttribute("aria-checked") ?? "false";
                
                if (ariaChecked.ToLower() == "false") {
                    Driver.SafeClick(checkSpan);
                    Logger.Info($"[DoctorPage] Clicked check span for {selectText}.");
                } else {
                    Logger.Info($"[DoctorPage] {selectText} is already checked. Skipping click.");
                }

                // Verification: Wait for it to appear in the right side panelAccordion
                try {
                    Logger.Info($"[DoctorPage] Verifying {selectText} in summary panel...");
                    var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));
                    wait.Until(d => {
                        var panelText = d.FindElement(By.Id("panelAccordion")).Text.ToLower();
                        return panelText.Contains(lowerMatch) || panelText.Contains(selectText.ToLower());
                    });
                    Logger.Info($"[DoctorPage] Verified: {selectText} is in summary.");
                } catch (WebDriverTimeoutException) {
                    Logger.Warn($"[DoctorPage] Verification timed out for {selectText}, but we already clicked it. NOT retrying to avoid unticking.");
                }
            } catch (Exception ex) {
                Logger.Warn($"[DoctorPage] Primary checkbox click failed for {selectText}: {ex.Message}. Trying fallback label click.");
                try {
                    var lowerMatch = selectText.ToLower().Replace(" ", "");
                    var labelXpath = $"//div[@id='gplabtree']//span[contains(@class, 'aciTreeText') and contains(translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ ', 'abcdefghijklmnopqrstuvwxyz'), '{lowerMatch}')]";
                    var label = Driver.FindElement(By.XPath(labelXpath));
                    Driver.SafeClick(label);
                } catch {
                    Logger.Error($"[DoctorPage] Failed to select {selectText} completely.");
                }
            }
            
            Driver.SmartWait(1); // Brief pause before next search
        }

        public void ClickLabCategory()
        {
            Logger.Info("[DoctorPage] Clicking 'Lab' category in Investigations.");
            var labLink = Driver.FindElement(By.XPath("//div[@id='investigations']//a[text()='Lab'] | //div[@id='investigations']//li[contains(., 'Lab')]"));
            Driver.SafeClick(labLink);
            Driver.SmartWait(1);
        }

        public void SaveGP()
        {
            Logger.Info("[DoctorPage] Saving General Prescription...");
            ClickSaveButton("Save GP");
        }

        public bool SaveAndPrintGP()
        {
            Logger.Info("[DoctorPage] Saving and Printing General Prescription...");
            
            string originalWindow = Driver.CurrentWindowHandle;
            var existingHandles = Driver.WindowHandles;
            
            ClickSaveButton("Save And Print GP");
            
            // Verify a print window/tab opened
            var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));
            bool printWindowOpened = false;
            try {
                wait.Until(d => d.WindowHandles.Count > existingHandles.Count);
                printWindowOpened = true;
                
                // Close all new windows (print previews)
                var newHandles = Driver.WindowHandles.Where(h => !existingHandles.Contains(h)).ToList();
                foreach (var handle in newHandles)
                {
                    try {
                        Driver.SwitchTo().Window(handle);
                        Logger.Info($"[DoctorPage] Print window opened: {Driver.Url}");
                        Driver.Close();
                    } catch { }
                }
                
                Driver.SwitchTo().Window(originalWindow);
                Logger.Info("[DoctorPage] Print window verified and closed. Returned to main window.");
            } catch (WebDriverTimeoutException) {
                Logger.Warn("[DoctorPage] No print window detected after Save And Print GP.");
                // Check if it printed in-page (some setups use window.print() on the same tab)
                try {
                    Driver.SwitchTo().Window(originalWindow);
                } catch { }
            }
            
            return printWindowOpened;
        }

        private void ClickSaveButton(string buttonText)
        {
            By[] saveLocators = {
                By.XPath($"//button[contains(., '{buttonText}')]"),
                By.XPath($"//a[contains(., '{buttonText}')]"),
                By.XPath($"//input[@value='{buttonText}']")
            };

            IWebElement saveBtn = null;
            foreach (var locator in saveLocators)
            {
                try {
                    saveBtn = Driver.FindElement(locator);
                    if (saveBtn.Displayed) break;
                } catch { }
            }

            if (saveBtn != null) {
                Driver.SafeClick(saveBtn);
                Logger.Info($"[DoctorPage] Clicked {buttonText}.");
            } else {
                Logger.Warn($"[DoctorPage] Could not find {buttonText} button, trying JS fallback.");
                string js = buttonText.Contains("Print") ? "$('.btn_blue:contains(\"Print\")').click();" : "$('.btn_orange:contains(\"Save\")').click();";
                ((IJavaScriptExecutor)Driver).ExecuteScript(js);
            }
            Driver.SmartWait(2);
        }
    }
}
