# Patient Module Automation Tests

This directory contains documentation for the automated Selenium tests covering the **Hospital -> Patient** sub-module.

## Overview
The test suite ensures that patient registration and various OPD ticket flows (Blank, Sticker, and Billing) work correctly and are accurately recorded in the accounting system.

## Test Workflow
The suite is optimized to be both thorough and fast, using the **Receptionist** role for all patient entry and billing actions.

### Phase 1: Patient Setup
*   **New Patient**: The first test registers a brand new patient using random data.
*   **Reuse**: Subsequent tests detect the existing Patient ID and search for that patient instead of registering a new one.

### Phase 2: OPD Ticket Configuration
*   The test opens the **Add Patient Info** modal (or "Create Sticker" for existing patients).
*   **Robustness & Stability**: The selection logic includes a **retry mechanism** and text-based matching to ensure **"Private OPD"** is correctly selected even if the modal takes time to populate.
*   It selects the first available Doctor and Service Type to satisfy system requirements.

### Phase 3: Branching Actions & Window Management
Depending on the specific test case, it performs one of the following:
1.  **Print Blank / Sticker**: Clicks the button, handles the popup, and returns to the main window.
2.  **Print & Make Bill**: 
    *   Clicks the button.
    *   **Automatically closes the Sticker window** (which triggers the billing page).
    *   **Switches to the new Billing Tab** (`/Cashier/InvoiceOPD`) to complete the transaction.

### Phase 4: Detailed Verification
For **all three flows**, the test performs a strict verification in the Accounting module:
*   It captures the **Bill Number** from the invoice.
*   It navigates to the **Bill Verification** page.
*   It searches by Patient ID and finds the exact matching bill row.
*   **Detail View**: It clicks the **Patient Name** link (`blueboldlink`) to open the detailed invoice view for final verification.

---

## How to Run the Tests

### **Run All Patient Tests**
```bash
dotnet test --filter "FullyQualifiedName~Tests.Hospital.Patient"
```

### **Run Specific Flows**
| Flow | Command |
| :--- | :--- |
| **Print Blank** | `dotnet test --filter "Name=VerifyPrintBlankFlow"` |
| **Print Sticker** | `dotnet test --filter "Name=VerifyPrintStickerFlow"` |
| **Make Bill** | `dotnet test --filter "Name=VerifyPrintAndMakeBillFlow"` |

---

## Related Files
*   **Test Script**: `Tests/Hospital/Patient/PatientTests.cs`
*   **Page Object (Form)**: `Pages/Hospital/Patient/PatientPage.cs`
*   **Page Object (Verify)**: `Pages/Hospital/Patient/BillVerificationPage.cs`
