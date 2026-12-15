# practicetestautomation.com
Project for practicing automation and building CI/CD pipeline

## Run the Playwright browser helper

Install the .NET 10 SDK and PowerShell (`pwsh`), then build the project and
install Playwright's Chromium browser:

```sh
dotnet build src/BrowserHelper.csproj
pwsh src/bin/Debug/net10.0/playwright.ps1 install chromium
```

Launch Chromium headlessly and open the practice site:

```sh
dotnet run --project src/BrowserHelper.csproj
```

Pass a URL to open a different page. Add `--headed` to show the browser; it
stays open until you press Enter:

```sh
dotnet run --project src/BrowserHelper.csproj -- --headed https://example.com
```
