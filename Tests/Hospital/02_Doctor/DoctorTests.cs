using DGCloudTest.Utilities;
using DGCloudTest.Pages.Hospital.Doctor;
using DGCloudTest.Tests.Shared;
using NUnit.Framework;
using Allure.NUnit.Attributes;

namespace DGCloudTest.Tests
{
    [TestFixture, Category("Doctor"), NonParallelizable]
    [AllureSuite("Hospital - Doctor Module")]
    public class A02_DoctorTests : BaseTest
    {
        private DoctorPrescriptionPage _doctorPage;

        [SetUp]
        public void LocalSetup()
        {
            _doctorPage = new DoctorPrescriptionPage(Driver);
        }

        [Test, Order(1)]
        [Description("Full Clinical Flow: Always registers a new patient for fresh testing.")]
        public void VerifyDoctorFullPrescriptionFlow()
        {
            // 1. Register a new patient (RegisterNewPatient handles the role switch to Receptionist internally)
            string pid = RegisterNewPatient();
            
            // 2. Click 'Print Blank' - this is often required for the Doctor to be able to save/print GP
            Logger.Info($"[DoctorTest] Performing Print Blank for fresh PID: {pid}");
            var patientPage = new Pages.Hospital.Patient.PatientPage(Driver);
            patientPage.ClickPrintBlank();
            patientPage.HandlePrintWindow();
            
            // 3. Switch to Doctor and find the new patient
            EnsureRole("Doctor");
            _doctorPage.NavigateToGeneralPrescription();
            _doctorPage.SearchPatient(pid);
            
            // 4. View and Fill Prescription Form
            _doctorPage.ViewPrescriptionByPid(pid);
            
            // 5. Fill Complains
            _doctorPage.FillComplains("fever");
            
            // 6. Fill Vitals (Default tab)
            _doctorPage.FillVitals("175", "82", "99.1");
            
            // 7. Past History Tab
            _doctorPage.SwitchToTab("#pastHistory");
            _doctorPage.SetTinyMceContent("customsheetTinyMcePastHistory", "Lorem ipsum dolor sit amet, consectetur adipiscing elit. Sed do eiusmod tempor incididunt ut labore et dolore magna aliqua.");
            
            // 8. Examination Tab
            _doctorPage.SwitchToTab("#examination");
            _doctorPage.SetListContent("customsheetTinyMceExamination", new List<string> {
                "BP: 120/80 mmHg",
                "Heart: No murmurs detected",
                "Lungs: Bilateral clear breath sounds",
                "Abdomen: Non-distended, soft",
                "Reflexes: 2+ symmetric"
            });
            
            // 9. Diagnosis Tab
            _doctorPage.SwitchToTab("#diagnosis");
            _doctorPage.SetListContent("customsheetTinyMceProvisionalDiagnosis", new List<string> {
                "Viral Syndrome",
                "Mild Respiratory Infection",
                "Dehydration risk",
                "Post-viral fatigue",
                "Nutritional counseling advised"
            });
            
            // 10. Treatment Tab
            _doctorPage.SwitchToTab("#treatment");
            _doctorPage.AddTreatmentDrug("abc");
            _doctorPage.SetListContent("customsheetTinyMceTreatmentNote", new List<string> {
                "Ensure patient stays hydrated",
                "Take medications after meals",
                "Follow up in 3 days if symptoms persist"
            });

            // 10.5 Advice Tab (Assuming standard naming convention)
            _doctorPage.SwitchToTab("#advice");
            _doctorPage.SetListContent("customsheetTinyMceAdvice", new List<string> {
                "Drink plenty of warm fluids",
                "Avoid cold and dusty environments",
                "Rest for at least 8 hours a day"
            });

            // 11. Investigations Tab
            _doctorPage.SwitchToTab("#investigations");
            Driver.SmartWait(5); // Increased to 5 sec as requested
            _doctorPage.ClickLabCategory();

            var investigations = new Dictionary<string, string> {
                { "cbc", "cbc" },
                { "sugar r", "sugar r" },
                { "esr", "esr" },
                { "hiv", "hiv antibody 1 & 2(spot)" },
                { "urine r", "urine r" }
            };
            foreach (var test in investigations)
            {
                _doctorPage.AddInvestigation(test.Key, test.Value);
            }
            
            // 12. Save and Print
            bool printSuccess = _doctorPage.SaveAndPrintGP();
            Assert.That(printSuccess, Is.True, "The print window did not open after clicking Save And Print GP.");
            
            Logger.Info($"[DoctorTest] Full clinical prescription flow (with Investigations) verified successfully for PID: {pid}");
        }
    }
}
