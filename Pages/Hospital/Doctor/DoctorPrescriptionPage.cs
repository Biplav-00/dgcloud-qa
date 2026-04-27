using OpenQA.Selenium;
using DGCloudTest.Utilities;
using DGCloudTest.Pages.Shared;

namespace DGCloudTest.Pages.Hospital.Doctor
{
    public class DoctorPrescriptionPage : BasePage
    {

        // Locators
        private readonly By _searchBox = By.Id("inputSearch");
        private readonly By _patientRows = By.CssSelector("#dyntable tbody tr");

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

        public void ViewPrescriptionByPid(string pid)
        {
            Logger.Info($"[DoctorPage] Attempting to click 'View' for PID: {pid}");
            
            // Find the row that contains the specific PID
            var rows = Driver.FindElements(_patientRows);
            IWebElement targetRow = null;

            foreach (var row in rows)
            {
                if (row.Text.Contains(pid))
                {
                    targetRow = row;
                    break;
                }
            }

            if (targetRow != null)
            {
                var viewButton = targetRow.FindElement(By.ClassName("btn_npe_bcScanGP"));
                Logger.Info($"[DoctorPage] Found row for {pid}. Clicking 'View'...");
                Driver.SafeClick(viewButton);
            }
            else
            {
                throw new NoSuchElementException($"Could not find a patient row containing PID: {pid}");
            }
        }
    }
}
