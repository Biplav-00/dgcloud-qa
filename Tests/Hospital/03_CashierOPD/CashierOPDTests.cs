using DGCloudTest.Utilities;
using DGCloudTest.Tests.Shared;
using DGCloudTest.Pages.Hospital.CashierOPD;
using DGCloudTest.Pages.Hospital.Doctor;
using NUnit.Framework;
using Allure.NUnit.Attributes;
using System;
using System.Collections.Generic;

namespace DGCloudTest.Tests
{
    [TestFixture, Category("CashierOPD"), NonParallelizable]
    [AllureSuite("Hospital - Cashier OPD Module")]
    public class A03_CashierOPDTests : BaseTest
    {
        private CashierOPDPage _cashierPage;

        [SetUp]
        public void LocalSetup()
        {
            _cashierPage = new CashierOPDPage(Driver);
        }

        [Test, Order(1)]
        [Description("Cashier OPD Flow: Tied to Doctor Prescription/Investigations.")]
        public void VerifyCashierOpdFlow()
        {
            // 1. Ensure we have a Patient ID (Tie with Doctor)
            if (string.IsNullOrEmpty(SharedPatientId))
            {
                Logger.Info("[CashierOPDTest] No shared Patient ID found. Running prerequisite Doctor flow...");
                PerformPrerequisiteDoctorFlow();
            }

            Logger.Info($"[CashierOPDTest] Proceeding with Cashier verification for PID: {SharedPatientId}");

            // 2. Switch to Cashier Role
            EnsureRole("Cashier OPD");

            // 3. Navigate to Invoice OPD
            _cashierPage.NavigateToInvoiceOpd();

            // 4. Load Invoice and Search for the Patient
            _cashierPage.ClickLoadInvoice();
            _cashierPage.SwitchToOpdBillItemsTab();
            _cashierPage.SearchInModal(SharedPatientId);

            // 5. Load the patient into the billing page
            _cashierPage.ClickLoadPatient(SharedPatientId);

            // 6. Assert Patient details are loaded
            bool isLoaded = _cashierPage.IsPatientDetailLoaded(SharedPatientId);
            Assert.That(isLoaded, Is.True, $"Patient {SharedPatientId} details were not loaded into the billing form.");

            // 7. Add 15 items manually via search
            var itemsToAdd = new List<string> 
            { 
                "Sugar PP", "SGPT", "SGOT", "Sugar F", 
                "Synovial fluids R/E", "Sputum Cytology", "Semen C/S", "SLIT Smear Test", "Sputum C/S",
                "LIVER FUNCTION TEST ( LFT )", "RENAL /KIDNEY FUNCTION TEST", "THYROID PROFILE",
                "BLOOD UREA NITROGEN",
            };

            Logger.Info($"[CashierOPDTest] Starting to add up to {itemsToAdd.Count} items...");
            foreach (var item in itemsToAdd)
            {
                try {
                    _cashierPage.AddItemByName(item);
                } catch (Exception ex) {
                    Logger.Warn($"[CashierOPDTest] Could not add item '{item}': {ex.Message}");
                }
            }

            // 8. Save the Invoice
            _cashierPage.SaveInvoice();

            Logger.Info($"[CashierOPDTest] Successfully completed Cashier OPD flow with multiple items for Patient: {SharedPatientId}");
        }

        private void PerformPrerequisiteDoctorFlow()
        {
            string pid = RegisterNewPatient();
            
            EnsureRole("Doctor");
            var doctorPage = new DoctorPrescriptionPage(Driver);
            doctorPage.NavigateToGeneralPrescription();
            doctorPage.SearchPatient(pid);
            Driver.SmartWait(5); // Wait for grid to refresh
            doctorPage.ViewPrescriptionByPid(pid);
            
            doctorPage.SwitchToTab("#investigations");
            doctorPage.ClickLabCategory();
            doctorPage.AddInvestigation("cbc", "cbc");
            
            doctorPage.SaveAndPrintGP();
            SharedPatientId = pid;
            
            Logger.Info($"[CashierOPDTest] Prerequisite Doctor flow completed for PID: {pid}");
        }
    }
}
