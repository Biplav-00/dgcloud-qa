# Hospital - Doctor Module Automation

This module automates the workflows for hospital doctors.

## **Overview**
The test suite validates that the Doctor can correctly view prescriptions for registered and billed patients. To ensure a clean and realistic end-to-end (E2E) environment, each test performs a full patient lifecycle setup before verifying the doctor's view.

## **Test Workflow**

### **Phase 1: Full Patient Setup (as Receptionist)**
*   **Registration**: The test first logs in as a **Receptionist** and registers a brand new patient with all mandatory fields.
*   **Billing**: It generates an OPD ticket and creates a bill (Print Blank).
*   **Verification**: It navigates to the **Accounting (Bill By Patient)** module to verify that the bill is correctly recorded. This ensures the patient is "active" in the system.

### **Phase 2: Doctor Interaction**
*   **Role Switch**: The test automatically switches roles to **Doctor**.
*   **Search**: It navigates to the **General Prescription** page and searches for the specific Patient ID (PID) generated in Phase 1.
*   **View**: It clicks the **View** action for the patient to confirm the prescription modal opens correctly.

## **Project Structure**
*   **Test Script**: `Tests/Hospital/Doctor/DoctorTests.cs`
*   **Page Object**: `Pages/Hospital/Doctor/DoctorPrescriptionPage.cs`
*   **Base Test**: `Tests/BaseTest.cs` (Handles shared setup and reporting)

## **Execution**
To run only the Doctor module tests:
```bash
dotnet test --filter "Category=Doctor"
```

## **Reporting & Artifacts**
Test results, including history and screenshots of any failures, are centralized at the project root:

*   **Allure Results**: `TestResults/allure-results/`
*   **Screenshots**: `TestResults/Screenshots/`

### **Viewing the Report**
```bash
allure serve TestResults/allure-results
```
