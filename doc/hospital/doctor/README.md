# Hospital - Doctor Module Automation

This module automates the workflows for hospital doctors.

## **Overview**
The test suite validates that the Doctor can correctly view prescriptions for registered and billed patients. To ensure a clean and realistic end-to-end (E2E) environment, each test performs a full patient lifecycle setup before verifying the doctor's view.

## **Test Workflow**

### **Phase 1: Full Patient Setup (as Receptionist)**
*   **Registration**: The test first logs in as a **Receptionist** and registers a brand new patient with all mandatory fields.
*   **Billing**: It generates an OPD ticket and creates a bill (Print Blank).
*   **Verification**: It navigates to the **Accounting (Bill By Patient)** module to verify that the bill is correctly recorded. This ensures the patient is "active" in the system.

### **Phase 2: Clinical Consultation (as Doctor)**
*   **Consultation Form**: Switches roles to **Doctor**, navigates to **General Prescription**, and opens the view for the new patient.
*   **Clinical Data**: Automates the entry of **Vitals**, **Complains**, **Past History**, **Examination**, and **Diagnosis** (using rich text editors and bulleted lists).
*   **Investigations**: Implements a robust laboratory ordering system:
    *   **Categorization**: Selects specific categories (e.g., 'Lab').
    *   **Keyword Search**: Types keywords (e.g., 'hiv', 'urine r') and waits for tree stabilization.
    *   **Precise Selection**: Uses `aria-checked` validation to select specific items like **'HIV antibody 1 & 2(spot)'** without accidental toggling.
    *   **Panel Verification**: Confirms items appear in the right-side summary panel before proceeding.
*   **Treatment**: Adds medications (e.g., 'abc') and clinical notes.
*   **Finalization**: Clicks **"Save And Print GP"** to complete the clinical lifecycle.

## **Project Structure**
*   **Test Script**: `Tests/Hospital/02_Doctor/DoctorTests.cs`
*   **Page Object**: `Pages/Hospital/Doctor/DoctorPrescriptionPage.cs`
*   **Base Test**: `Tests/Shared/BaseTest.cs` (Handles shared setup and reporting)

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
