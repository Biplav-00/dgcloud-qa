# Cashier OPD Module Tests

This module handles the billing and invoicing for Outpatient Department (OPD) services, focusing on the seamless transition from clinical requests (Doctor) to financial billing (Cashier).

## Automation Flow (Integrated Sequence)

The tests follow a strict alphabetical and logical order to ensure data consistency:

1.  **Registration (`A01_PatientTests`)**:
    *   Registers a fresh patient and captures the unique **Patient ID (PID)**.
2.  **Clinical Setup (`A02_DoctorTests`)**:
    *   Switches to the **Doctor** role.
    *   Adds medical history, vitals, and specifically **Lab Investigations** (CBC, Sugar, etc.).
    *   Saves the clinical prescription to the database.
3.  **Billing & Invoicing (`A03_CashierOPDTests`)**:
    *   Switches to the **Cashier OPD** role.
    *   Loads the invoice using the shared **PID**.
    *   **Dynamic Item Addition**: Adds 13 additional lab items to the bill.
    *   **Random Doctor Selection**: For items requiring a consultant (e.g., Sugar R/PP), the automation automatically handles the "Doctor Needed" modal by picking a valid doctor randomly from the Select2 dropdown.
    *   **Finalization**: 
        *   Clicks **Save and Print**.
        *   Automatically handles the **Confirmation Dialog** by clicking the **OK** button (`#popup_ok`).
        *   Waits 5 seconds for the **Print Window**, then automatically closes it to return focus to the main application.

## How to Run

### Run the Complete Hospital Suite:
```bash
dotnet test
```

### Run Tied Doctor & Cashier Sequence (Recommended):
This ensures the Cashier has a valid patient and pending investigations to bill.
```bash
dotnet test --filter "Category=Doctor|Category=CashierOPD"
```

### Run Only Cashier OPD Tests:
If run alone, the test will automatically perform a "mini" registration/doctor setup if it doesn't find a shared PID.
```bash
dotnet test --filter Category=CashierOPD
```

## Key Technical Features
*   **Sequential Execution**: Classes are prefixed with `A01`, `A02`, `A03` to force the correct business logic flow.
*   **Non-Parallelizable**: Marked as `NonParallelizable` to prevent session/role conflicts in the ERP.
*   **Select2 Integration**: Robust handling of dynamic Select2 dropdowns for random doctor selection.
*   **Window Management**: Automated switching and closing of transient print windows.

## File Locations
*   **Test Class**: [A03_CashierOPDTests.cs](../../../Tests/Hospital/03_CashierOPD/CashierOPDTests.cs)
*   **Page Object**: [CashierOPDPage.cs](../../../Pages/Hospital/CashierOPD/CashierOPDPage.cs)
