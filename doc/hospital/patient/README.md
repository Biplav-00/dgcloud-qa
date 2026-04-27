# Patient Module Automation Tests

This directory contains documentation for the automated Selenium tests covering the **Hospital -> Patient** sub-module.

## Overview
The test suite ensures that patient registration, various OPD ticket flows (Blank, Sticker, and Billing), and patient lookup work correctly and are accurately recorded in the accounting system. The suite is optimized for **speed and parallel execution**.

## Test Workflow
The suite utilizes the **Receptionist** role and is designed to run multiple tests simultaneously without cross-contamination.

### Phase 1: High-Speed Registration
*   **Independent State**: Each test registers a brand **new patient** from scratch. This ensures every test run is isolated and avoids "duplicate ticket" errors in the ERP.
*   **Optimized Entry**: All required fields (including **Place/Tole**) are filled immediately, and the "Add Patient Info" button is clicked without artificial delays.

### Phase 2: OPD Ticket Configuration
*   **PID Capture**: The system automatically extracts the **Patient ID (PID)** from the OPD Ticket modal.
*   **Robustness**: The selection logic includes text-based matching to ensure **"Private OPD"** is correctly selected even in high-load parallel environments.

### Phase 3: Optimized Redirection & Redirection
Depending on the specific test case, it performs one of the following:
1.  **Print Blank / Sticker**: Clicks the button and handles browser print dialogs efficiently (closing them within 1-2 seconds).
2.  **Print & Make Bill**: 
    *   Switches to the new Billing Tab (`/Cashier/InvoiceOPD`).
    *   **Wait Capping**: Interaction waits are capped at a strict **4 seconds** to maintain maximum throughput.

### Phase 4: Multi-Layered Verification
For **all three flows**, the test performs a strict verification in the Accounting module (`Bill By Patient`):
1.  **Direct Capture**: Attempts to grab the Bill Number from the invoice popup.
2.  **Accounting Fallback**: If the popup is blocked, the test automatically searches for the patient's PID in the Accounting module and retrieves the **latest bill** from the results table.
3.  **Detail View**: It clicks the **Patient Name** link to open the detailed invoice view, confirming the record exists in the system database.

### Phase 5: Find Patient by PID
A dedicated test verifies the **Find Patient** lookup feature:
1.  **Register**: Creates a new patient and captures the PID.
2.  **Navigate**: Goes to a fresh Patient Entry page.
3.  **Search**: Opens the Find Patient modal, enters the numeric PID, and searches.
4.  **Assert**: Verifies the patient's first name is populated on the form after selection.

---

## Parallel Execution Configuration
The suite is configured for **Parallel Children** execution (individual test methods run concurrently).
*   **Worker Count**: Defaulted to **2 workers** for optimal stability on standard dev machines.
*   **Config File**: Managed via `Tests/GlobalUsings.cs` using the `[assembly: Parallelizable]` attribute.

---

## How to Run the Tests

### **Run All Patient Tests**
```bash
dotnet test --filter "Category=Patient"
```

### **Run Specific Flows**
| Flow | Command |
| :--- | :--- |
| **Print Blank** | `dotnet test --filter "Name=VerifyPrintBlankFlow"` |
| **Print Sticker** | `dotnet test --filter "Name=VerifyPrintStickerFlow"` |
| **Make Bill** | `dotnet test --filter "Name=VerifyPrintAndMakeBillFlow"` |
| **Find by PID** | `dotnet test --filter "Name=VerifyFindPatientByPid"` |

---

## Failure Handling & Reporting

All test output is centralized under the `TestResults/` folder at the project root:

```
TestResults/
├── Screenshots/          # Failure screenshots (auto-captured)
└── allure-results/       # Allure report data (JSON + attachments)
```

### **How it works:**
1. A test **fails** → `Teardown` detects the failure status.
2. A **screenshot** is captured and saved to `TestResults/Screenshots/`.
3. The screenshot is also **attached** to the Allure report data in `TestResults/allure-results/`.
4. The browser is **closed**.

### **View the Report**
```bash
allure serve TestResults/allure-results
```

> **Note:** `TestResults/` is already in `.gitignore` and survives `dotnet clean`.

---

## Related Files
*   **Test Script**: `Tests/Hospital/Patient/PatientTests.cs`
*   **Page Object (Form)**: `Pages/Hospital/Patient/PatientPage.cs`
*   **Page Object (Verify)**: `Pages/Hospital/Patient/BillVerificationPage.cs`
*   **Base Test (Failure Handling)**: `Tests/BaseTest.cs`
*   **Allure Config**: `allureConfig.json`
