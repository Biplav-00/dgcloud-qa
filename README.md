# DG Cloud ERP Automation Suite

This project is an automated testing suite for the **DG Cloud ERP** application built in C# using Selenium WebDriver and the NUnit test framework. It is designed to evaluate complex UI workflows, handling asynchronous AJAX calls, highly dynamic DOM manipulations, and multiple tabs/windows seamlessly.

## Project Structure

The project strictly follows the **Page Object Model (POM)** pattern to keep tests strictly readable, reusable, and cleanly separated from the underlying locator logic.

```
erp_1/
├── Configuration/
│   └── ConfigManager.cs       # Manages environment variables and application URLs
├── Pages/
│   ├── BasePage.cs            # Shared Selenium methods and global navigation features
│   ├── LoginPage.cs           # Core login logic
│   ├── NavigationPage.cs      # Handles side-bar navigation and User Role switching
│   └── Hospital/Patient/
│       └── PatientPage.cs     # Patient Entry logic, OPD Ticket Modal, and Billing popup handling
├── Tests/
│   ├── BaseTest.cs            # Initializer. Connects to Selenium Grid, captures screenshots
│   └── Hospital/Patient/
│       └── PatientTests.cs    # Encapsulated end-to-end user workflows
├── Utilities/
│   ├── DriverManager.cs       # Automates ChromeDriver setup and bypasses system popups
│   └── WebDriverExtensions.cs # SafeClick and SafeSendKey integrations to prevent random DOM stale issues
└── docker-compose.yml         # Selenium Grid Hub & Node setup for isolated environment execution
```

## Key Functional Workflows

Currently, this robust automated suite targets the complete **Patient Reception and Billing** lifecycle. 

### The `VerifyPrintBlankFlow` Test
Located in `PatientTests.cs`, this test simulates the end-to-end journey of a Receptionist registering a new patient and issuing an OPD ticket.

1. **Authentication:** Logs into `https://test.dgcloudapp.com` as an Admin.
2. **Context Switching:** Dynamically interacts with a `Select2` dropdown to switch the role context to **Receptionist**.
3. **Data Entry:** Navigates to the `New Patient Entry` module and successfully populates the form with randomized, valid data (Name, Age, Address, Mobile).
4. **Popup Configuration:** Clicks "Add Patient Info" which spawns an AJAX-injected modal overlay on the main viewport.
    - Utilizes injected `IJavaScriptExecutor` patterns to seamlessly assign index values to deeply nested, hidden `Select2` components (Ticket Type, Doctor, Service Type).
5. **Print Bypassing:** Clicks the "Print Blank" button. 
    - A new browser window (`about:blank` converted to a PDF generation preview) physically spawns. 
    - The suite handles this native OS interruption through Selenium via the `--kiosk-printing` driver argument, instantly overriding system print dialog blocks to physically simulate a physical click action and prompt closure.
6. **Billing Completion:** Upon print fulfillment, the ERP system initiates a logical redirect strictly bringing the overlay view towards the Billing dashboard. 
    - The framework continuously scans open `WindowHandles` and actively triggers an XPath search targeting `Save and Print Bill` components to reliably complete the invoice logic without failure.

## Selenium Grid & Scaling

This project utilizes a Hub-and-Node Selenium Grid architecture via Docker. This allows you to run multiple tests simultaneously across different browser containers.

### Starting the Grid
```bash
# Start the hub and a single Chrome node
docker compose up -d
```

### Scaling for High Performance (Multi-node)
To speed up test execution, you can scale the number of browser nodes. This allows the NUnit framework to distribute tests across multiple containers automatically.
```bash
# Scale to 3 concurrent Chrome containers
docker compose up -d --scale chrome-node=3
```

## Parallel Execution

Tests are configured to run in parallel at the assembly level to maximize efficiency when using a Multi-node Grid. This configuration is located in `Tests/GlobalUsings.cs`:

- **ParallelScope.All**: Enables parallel execution for both classes and individual test methods.
- **LevelOfParallelism**: Currently set to **3**, which matches the number of Docker nodes defined in the suggested scale command.

## Running the Tests

Ensure the Selenium grid is up and running via Docker, then execute:

```bash
# Run the entire suite (parallel by default)
dotnet test

# Run a specific workflow
dotnet test --filter "Name=VerifyPrintBlankFlow"
```

