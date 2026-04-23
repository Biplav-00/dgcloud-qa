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
Detailed documentation for specific modules and test workflows can be found in the `doc/` directory:

*   [**Patient Module Tests**](file:///home/dev/Desktop/project/Work/ERP/erp_1/doc/hospital/patient/README.md) - Detailed flow for registration and billing.

---

## Getting Started

### 1. Start Selenium Grid (Docker)
```bash
docker compose up -d --scale chrome-node=3
```

### 2. Run Tests
```bash
# Run all tests
dotnet test

# Run tests for a specific module
dotnet test --filter "FullyQualifiedName~Tests.Hospital.Patient"
```

