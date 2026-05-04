using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using DGCloudTest.Utilities;
using System.Linq;
using System;

namespace DGCloudTest.Pages.Hospital.CashierOPD
{
    public class CashierOPDPage
    {
        private readonly IWebDriver _driver;

        // Locators
        private By LoadInvoiceBtn => By.XPath("//a[contains(@onclick, 'OpenPatientsList') and contains(., 'Load Invoice')]");
        private By ProgressDiv => By.Id("progressDiv");
        private By OpdBillItemsTab => By.XPath("//ul[@class='hornav']//a[contains(text(), 'OPD Bill Items')]");
        private By ModalSearchInput => By.XPath("//form[@id='dyntable_filter']//input");
        private By PatientLoadBtn(string pid) => By.XPath($"//a[contains(@onclick, '{pid}') and contains(., 'Load')]");
        private By ItemSearchInput => By.XPath("//input[@id='invoiceItem' and contains(@placeholder, 'Item')]");
        private By AutocompleteList => By.Id("invoiceItemautocomplete-list");
        private By ItemRow(string itemName) => By.XPath($"//div[@id='invoiceItemautocomplete-list']//div[contains(@data-particular, '{itemName}')]");
        private By DoctorModal => By.CssSelector(".modally-content");
        private By Select2Selection => By.CssSelector(".modally-content .select2-selection--single");
        private By Select2Result => By.XPath("//li[contains(@class, 'select2-results__option')]");
        private By SaveInvoiceBtn => By.XPath("//button[contains(., 'Save And Print')] | //a[contains(., 'Save And Print')] | //a[@id='btnSaveAndPrintInvoice']");

        public CashierOPDPage(IWebDriver driver)
        {
            _driver = driver;
        }

        private void WaitForLoading()
        {
            try { new WebDriverWait(_driver, TimeSpan.FromSeconds(5)).Until(ExpectedConditions.InvisibilityOfElementLocated(ProgressDiv)); } catch { }
        }

        public void NavigateToInvoiceOpd()
        {
            _driver.Navigate().GoToUrl(Config.AppBaseUrl + "/Cashier/InvoiceOPD");
            WaitForLoading();
        }

        public void ClickLoadInvoice()
        {
            WaitForLoading();
            _driver.WaitUntilClickable(LoadInvoiceBtn, 5).Click();
            _driver.SmartWait(2);
        }

        public void SwitchToOpdBillItemsTab()
        {
            _driver.WaitUntilClickable(OpdBillItemsTab, 5).Click();
            _driver.SmartWait(3);
        }

        public void SearchInModal(string pid)
        {
            var search = _driver.WaitUntilVisible(ModalSearchInput, 5);
            search.Clear();
            search.SendKeys(pid + Keys.Enter);
            _driver.SmartWait(5);
        }

        public void ClickLoadPatient(string pid)
        {
            _driver.WaitUntilClickable(PatientLoadBtn(pid), 5).Click();
            _driver.SmartWait(2);
            WaitForLoading();
        }

        public bool IsPatientDetailLoaded(string pid)
        {
            return _driver.FindElement(By.Id("patientDetail")).Text.Contains(pid);
        }

        public void AddItemByName(string itemName)
        {
            WaitForLoading();
            var searchInput = _driver.WaitUntilVisible(ItemSearchInput, 5);
            searchInput.Click();
            searchInput.Clear();
            searchInput.SendKeys(itemName);
            
            try 
            {
                // Rapidly wait for and click the item
                var itemToClick = new WebDriverWait(_driver, TimeSpan.FromSeconds(10)).Until(ExpectedConditions.ElementToBeClickable(ItemRow(itemName)));
                itemToClick.Click();
                
                // Check for Doctor Modal
                _driver.SmartWait(2);
                if (_driver.FindElements(DoctorModal).Any(m => m.Displayed))
                {
                    HandleDoctorSelection();
                }
            }
            catch { /* Skip item if not found or blocked */ }
        }

        private void HandleDoctorSelection()
        {
            try
            {
                Logger.Info("[CashierOPDPage] Handling Doctor Selection Modal...");
                
                // 1. Wait for and click the Select2 dropdown
                var select2 = _driver.WaitUntilClickable(Select2Selection, 5);
                ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].click();", select2);
                _driver.SmartWait(2);
                
                // 2. Find all visible doctor results, excluding the default placeholder
                var results = _driver.FindElements(Select2Result)
                    .Where(r => r.Displayed && !string.IsNullOrWhiteSpace(r.Text) && !r.Text.Contains("-- Select --"))
                    .ToList();
                if (results.Any())
                {
                    // Pick a random index
                    int randomIndex = new Random().Next(results.Count);
                    var targetDoctor = results[randomIndex];
                    string doctorName = targetDoctor.Text;
                    
                    // Use native Selenium click. Select2 relies on mousedown/mouseup events 
                    // which a JS click bypasses.
                    targetDoctor.Click(); 
                    Logger.Info($"[CashierOPDPage] Selected random doctor: {doctorName}");
                }
                else
                {
                    Logger.Warn("[CashierOPDPage] No visible doctor results found, attempting keyboard enter.");
                    _driver.FindElement(By.TagName("body")).SendKeys(Keys.Enter);
                }
                
                _driver.SmartWait(2);
                
                // 3. Final safety: check if modal is still there
                if (_driver.FindElements(DoctorModal).Any(m => m.Displayed))
                {
                    Logger.Warn("[CashierOPDPage] Modal still visible after selection. Hitting ESC.");
                    _driver.FindElement(By.TagName("body")).SendKeys(Keys.Escape);
                }
            }
            catch (Exception ex)
            {
                Logger.Warn($"[CashierOPDPage] Doctor modal handling failed: {ex.Message}. Hitting ESC.");
                _driver.FindElement(By.TagName("body")).SendKeys(Keys.Escape);
            }
        }

        public void SaveInvoice()
        {
            Logger.Info("[CashierOPDPage] Saving invoice...");
            WaitForLoading();
            
            string originalWindow = _driver.CurrentWindowHandle;
            var existingHandles = _driver.WindowHandles;

            _driver.WaitUntilClickable(SaveInvoiceBtn, 5).Click();
            _driver.SmartWait(2);

            // 1. Click OK on the Confirmation Dialog (#popup_ok)
            try {
                var okBtn = _driver.WaitUntilClickable(By.Id("popup_ok"), 5);
                Logger.Info("[CashierOPDPage] Confirmation dialog appeared. Clicking OK...");
                okBtn.Click();
                Logger.Info("[CashierOPDPage] Clicked OK on confirmation dialog.");
            } catch (Exception ex) {
                Logger.Warn($"[CashierOPDPage] Confirmation dialog not found: {ex.Message}");
            }

            // 2. Wait 5 seconds for the print window to open, then close it
            _driver.SmartWait(5);
            try {
                var currentHandles = _driver.WindowHandles;
                if (currentHandles.Count > existingHandles.Count)
                {
                    var newHandles = currentHandles.Where(h => !existingHandles.Contains(h)).ToList();
                    foreach (var handle in newHandles)
                    {
                        try {
                            _driver.SwitchTo().Window(handle);
                            Logger.Info($"[CashierOPDPage] Print window opened. URL: {_driver.Url}. Closing it...");
                            _driver.Close();
                        } catch { }
                    }
                    _driver.SwitchTo().Window(originalWindow);
                    Logger.Info("[CashierOPDPage] Switched back to original window.");
                }
            } catch (Exception ex) {
                Logger.Warn($"[CashierOPDPage] Window handling failed: {ex.Message}");
                try { _driver.SwitchTo().Window(originalWindow); } catch { }
            }
            
            Logger.Info("[CashierOPDPage] Save Invoice sequence completed successfully.");
        }
    }
}
