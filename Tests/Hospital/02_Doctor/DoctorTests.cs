using DGCloudTest.Utilities;
using DGCloudTest.Pages.Hospital.Doctor;
using DGCloudTest.Tests.Shared;
using NUnit.Framework;
using Allure.NUnit.Attributes;

namespace DGCloudTest.Tests
{
    [TestFixture, Category("Doctor")]
    [AllureSuite("Hospital - Doctor Module")]
    public class A02_DoctorTests : BaseTest
    {
        private DoctorPrescriptionPage _doctorPage;

        [SetUp]
        public void LocalSetup()
        {
            _doctorPage = new DoctorPrescriptionPage(Driver);
        }

        [Test, Order(4)]
        [Description("Registers a patient, makes a bill, verifies it in accounting, then logs in as Doctor to view prescription.")]
        public void VerifyDoctorViewPrescriptionFlow()
        {
            // 1. Full Patient Setup (Registration + Billing + Accounting Verification)
            var (targetPid, billNo) = RegisterAndVerifyPatientFlow();
            Logger.Info($"[DoctorTest] Successfully prepared patient {targetPid} with bill {billNo}.");

            // 2. Authenticate and change role to Doctor
            EnsureRole("Doctor");
            _doctorPage.NavigateToGeneralPrescription();

            Logger.Info($"[DoctorTest] Searching for PID: {targetPid}");
            _doctorPage.SearchPatient(targetPid);

            // 3. Click 'View' for that patient
            _doctorPage.ViewPrescriptionByPid(targetPid);

            // 4. Final verification
            Driver.SmartWait(3);
            Logger.Info("[DoctorTest] Prescription view opened successfully.");
        }
    }
}
