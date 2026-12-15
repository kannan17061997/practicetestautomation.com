# Practice Test Automation

A reusable Playwright automation framework using .NET and MSTest, with Page Objects and tests for [Practice Test Automation](https://practicetestautomation.com/).

## Requirements

- .NET 11 SDK
- PowerShell (`pwsh`) for installing Playwright browsers

## Setup

Restore the project and install Chromium and its operating-system dependencies:

```sh
dotnet restore
pwsh bin/Debug/net11.0/playwright.ps1 install --with-deps chromium
```

## Run the tests

```sh
dotnet test
```

Set `PLAYWRIGHT_BASE_URL` to run the suite against another environment:

```sh
PLAYWRIGHT_BASE_URL=https://staging.example.com/ dotnet test
```

The test suite uses isolated browser contexts and runs headlessly by default. `Framework/Pages` contains page objects, `Framework/TestSettings.cs` validates environment configuration, and `Tests` contains the MSTest scenarios. Add new pages and tests in those locations.
