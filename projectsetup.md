# Project Environment Setup

This project uses environment variables to configure test execution. These variables manage everything from the target application URL and credentials to how the Selenium browsers are launched (locally or via Docker Grid).

## Setting up your `.env` file

At the root of the project (e.g. `/home/dev/Desktop/project/Work/ERP/erp_1/`), create a file named exactly `.env`. The test framework will automatically load variables from this file when you run `dotnet test`.

Here is a template you can copy and paste into your `.env` file:

```env
# Application Credentials & URLs (Required)
APP_BASE_URL=https://your-erp-domain.com
APP_USERNAME=your_username
APP_PASSWORD=your_password

# Selenium Execution Mode (Optional)
IS_LOCAL_SETUP=false
SEL_GRID_HUB_URL=http://localhost:4444
```

## Environment Variables Explained

### Required Variables
These variables must be set. If they are missing or blank, the test suite will instantly fail before opening a browser (via `Config.Validate()`).

| Variable Name | Description | Possible/Example Values |
| :--- | :--- | :--- |
| `APP_BASE_URL` | The root URL of the DGCloud ERP system you are testing. | `https://your-erp-domain.com`, `http://localhost:5000` |
| `APP_USERNAME` | The username used to log into the ERP. | `test_user`, `Receptionist_Test`, `SuperAdmin` |
| `APP_PASSWORD` | The password for the specified user. | `secure_password` |

### Optional Variables (Selenium Grid Configuration)
These variables control *where* the Chrome browser actually opens. 

| Variable Name | Description | Possible/Example Values |
| :--- | :--- | :--- |
| `IS_LOCAL_SETUP` | Determines whether to use a local ChromeDriver (pops up a visible browser on your machine) or send the tests to a remote Selenium Grid/Docker hub. | `true` (Runs locally), `false` (Runs on Grid) |
| `SEL_GRID_HUB_URL` | If `IS_LOCAL_SETUP` is `false`, this is the URL the tests will connect to for execution. | `http://localhost:4444`, `http://your-grid-server:4444` |

---

## Example Scenarios

**Scenario 1: Running tests visibly on your local machine**
If you want to see the browsers popping up on your screen to watch the tests run, use this configuration:
```env
APP_BASE_URL=https://your-erp-domain.com
APP_USERNAME=your_username
APP_PASSWORD=your_password
IS_LOCAL_SETUP=true
```

**Scenario 2: Running tests silently in the background via Docker Grid**
If you are running tests on a CI/CD server, or you have Selenium Docker containers running in the background, use this configuration:
```env
APP_BASE_URL=https://your-erp-domain.com
APP_USERNAME=your_username
APP_PASSWORD=your_password
IS_LOCAL_SETUP=false
SEL_GRID_HUB_URL=http://localhost:4444
```

---

## Parallel Execution Configuration

By default, the tests are configured to run in parallel to speed up execution. 

### Setting the Default (Codebase)
The default number of concurrent browsers (workers) is hardcoded in the `Tests/GlobalUsings.cs` file using an assembly attribute:
```csharp
[assembly: LevelOfParallelism(2)]
```
*Note: This number should be less than or equal to the maximum number of Chrome nodes available in your Selenium Grid.*

### Overriding Dynamically
Because NUnit initializes its parallel execution engine *before* it loads the `.env` file, **you cannot control parallelism using a `.env` variable**. 

Instead, if you want to override the `GlobalUsings.cs` default dynamically (like in a CI/CD pipeline), you can pass it directly via the command line:

```bash
dotnet test -- NUnit.NumberOfTestWorkers=4
```
