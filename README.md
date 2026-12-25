# Practice Test Automation

A UI test automation framework for [Practice Test Automation](https://practicetestautomation.com/), built with C#, .NET, Playwright, and MSTest.

## Requirements

- .NET 11 SDK
- PowerShell
- Allure Commandline

## Set up the browser

From the repository root, build the test project and install Playwright's Chromium browser:

```powershell
dotnet build
.\bin\Debug\net11.0\playwright.ps1 install chromium
```

## Run the tests

```powershell
dotnet test
```

The browser is currently configured to launch in headed mode, so a desktop session is required to run the tests.

## Test report

Run the test suite and generate an Allure dashboard using the Windows batch file:

```bat
run-tests.bat
```

The batch file runs `dotnet build`, `dotnet test`, and then generates a single-file Allure report. It clears previous Allure results first and creates:

- `allure-results/` - Allure test results and failure screenshot attachments
- `Reports/allure-report/` - generated HTML dashboard
- `TestResults/test-results.trx` - MSTest results, including failure details

Open the generated dashboard by double-clicking `Reports/allure-report/index.html` in File Explorer. The single-file report embeds the dashboard data, so it does not need to be served over HTTP.

Failed browser tests capture a full-page screenshot and attach it to the test in Allure.
Each login scenario also reports its navigation, form entry, submit, and verification steps with individual statuses and failure details.

The GitHub Actions workflow runs on pushes to `main` and can also be started manually. It builds and tests the project, generates the single-file Allure report, and uploads only `Reports/allure-report/index.html` as a downloadable artifact retained for 14 days. Find it under the workflow run's **Artifacts** section; it is not published as a website.

## Framework structure

- `Tests/` contains MSTest test cases. The login tests cover successful login and invalid-credential scenarios.
- `Pages/` contains page objects and Playwright locators.
- `Actions/` contains shared browser actions and page assertions.
- `Utilities/pageURL.cs` stores the practice login page URL.
- `Utilities/lauchbrowser.cs` configures the Playwright browser and test page.

## Install Allure

- Open poweshell
  ```bash
    iex (new-object net.webclient).downloadstring('https://get.scoop.sh')
    scoop install allure
  ```
## Planned work

- Build a simple framework
    - Configure browser related - Done
    - configure URLs page - Done
    - configure Page file - Done
    - configure actions file - Done
    - Build testcases - Done
- Parallel execution - Done
- Reuse browser and page - Done
- Test reports - Done
- Capture screenshots for failures and show with the test report output - Done
- Clearing old test results before starting next run
- Report per-step execution details - Done
- CI/CD pipeline - Done
