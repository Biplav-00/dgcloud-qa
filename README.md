# DG Cloud ERP Automation Suite

This project is an automated testing suite for the **DG Cloud ERP** application built in C# using Selenium WebDriver and the NUnit test framework. It is designed to evaluate complex UI workflows, handling asynchronous AJAX calls, highly dynamic DOM manipulations, and multiple tabs/windows seamlessly.

## Project Architecture
The project follows the **Page Object Model (POM)** pattern to ensure tests are readable, maintainable, and decoupled from UI changes.

*   **Pages/**: Contains Page Object classes representing different ERP screens.
*   **Tests/**: Contains the actual test scenarios and test lifecycle logic (`BaseTest.cs`).
*   **Utilities/**: Shared helper classes for WebDriver management and custom wait logic.
*   **Configuration/**: Manages environment variables and application settings.

## Technology Stack
*   **Language**: C# (.NET 8.0)
*   **Automation**: Selenium WebDriver
*   **Framework**: NUnit
*   **Reporting**: Allure Reports
*   **Data Generation**: Bogus (for realistic fake patient data)
*   **Infrastructure**: Docker Compose (Selenium Grid Hub & Nodes)

## Detailed Documentation
For deep dives into specific areas of the project, please refer to the documentation files below:

*   **[Project Environment Setup](projectsetup.md)** - Instructions on configuring the `.env` file, setting up credentials, and managing parallel execution.
*   **[Patient Module Tests](doc/hospital/patient/README.md)** - Detailed flow for patient registration, OPD ticketing, and billing verification.
*   **[Doctor Module Tests](doc/hospital/doctor/README.md)** - Detailed clinical workflow covering prescriptions, vitals, diagnosis, investigations, and saving GP forms.
*   **[Cashier OPD Module Tests](doc/hospital/cashier_opd/README.md)** - Billing and invoicing flow tied to clinical investigations.

---

## Getting Started

### 1. Environment Configuration
Before running tests, ensure your `.env` file is set up correctly. See the **[Project Setup Guide](projectsetup.md)** for detailed instructions.

### 2. Start Selenium Grid (Optional)
If you are running tests against a local Docker Grid (ensure `IS_LOCAL_SETUP=false` in `.env`):
```bash
docker compose up -d --scale chrome-node=2
```

### 3. Run Tests
```bash
# Run all tests (executes in parallel as configured)
dotnet test

# Run tests for a specific category
dotnet test --filter "Category=Patient"
dotnet test --filter "Category=Doctor|Category=CashierOPD"
```

## Parallel Execution

The suite is configured for **Parallel Children** execution, meaning individual test methods within a class run concurrently where possible.

### Adjusting Parallelism Level
To change the number of concurrent tests:
1.  Open **[Tests/GlobalUsings.cs](Tests/GlobalUsings.cs)**.
2.  Update the value in `[assembly: LevelOfParallelism(4)]`.

### Scaling Infrastructure
If running on Selenium Grid, ensure you scale your nodes to match your parallelism level:
```bash
docker compose up -d --scale chrome-node=4
```

> [!NOTE]
> Some complex clinical workflows (Doctor and Cashier OPD) are marked as `NonParallelizable` to prevent data and session conflicts within the ERP. These will always run sequentially.

