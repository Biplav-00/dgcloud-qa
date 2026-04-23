# Hospital Module - Patient Tests

This document lists all automated test cases currently implemented for the Patient sub-module within the Hospital module.

## Workflow: Patient Registration & OPD Billing

All tests in this class follow a common registration flow using randomized data (via Bogus) before branching into specific billing actions.

### 1. VerifyPrintBlankFlow
- **Description**: Full flow for Patient Entry, OPD Ticket selection, and printing a blank ticket.
- **Command**: 
  ```bash
  dotnet test --filter "Name=VerifyPrintBlankFlow"
  ```
- **Actions**:
    - Fills patient details.
    - Configures OPD ticket.
    - Clicks 'Print Blank'.
    - Handles the browser print window.
    - Completes the workflow by clicking 'Save and Print Bill'.

### 2. VerifyPrintStickerFlow
- **Description**: Full flow for Patient Entry, OPD Ticket selection, and printing a sticker.
- **Command**: 
  ```bash
  dotnet test --filter "Name=VerifyPrintStickerFlow"
  ```
- **Actions**:
    - Fills patient details.
    - Configures OPD ticket.
    - Clicks 'Print Sticker'.
    - Handles the browser print window.
    - Completes the workflow by clicking 'Save and Print Bill'.

### 3. VerifyPrintAndMakeBillFlow
- **Description**: Full flow for Patient Entry, OPD Ticket selection, and using the "Print and Make Bill" shortcut.
- **Command**: 
  ```bash
  dotnet test --filter "Name=VerifyPrintAndMakeBillFlow"
  ```
- **Actions**:
    - Fills patient details.
    - Configures OPD ticket.
    - Clicks 'Print And Make Bill' (Shortcuts the manual save step).
    - Handles the browser print window.

---
*Note: These tests are designed to run in parallel across the Selenium Grid nodes.*
