$projectDirectory = (Resolve-Path (Join-Path $PSScriptRoot "..")).Path
$allureResultsDirectory = Join-Path $projectDirectory "allure-results"
$allureReportDirectory = Join-Path $projectDirectory "Reports\allure-report"
$trxDirectory = Join-Path $projectDirectory "TestResults"

if (-not (Get-Command allure -ErrorAction SilentlyContinue)) {
    Write-Error "Allure CLI was not found on PATH. Install it before running this script."
    exit 1
}

Push-Location $projectDirectory
$previousAllureResultsDirectory = $env:ALLURE_RESULTS_DIRECTORY
try {
    $env:ALLURE_RESULTS_DIRECTORY = $allureResultsDirectory
    dotnet test --results-directory $trxDirectory --logger "trx;LogFileName=test-results.trx"
    $testExitCode = $LASTEXITCODE
}
finally {
    $env:ALLURE_RESULTS_DIRECTORY = $previousAllureResultsDirectory
    Pop-Location
}

if (-not (Get-ChildItem -LiteralPath $allureResultsDirectory -Filter "*-result.json" -File)) {
    Write-Error "No Allure test results were created in $allureResultsDirectory"
    if ($testExitCode -eq 0) {
        exit 1
    }
    exit $testExitCode
}

allure generate $allureResultsDirectory --clean --single-file --output $allureReportDirectory
if ($LASTEXITCODE -ne 0) {
    Write-Error "Allure report generation failed."
    exit $LASTEXITCODE
}

Write-Host "Allure report generated: $allureReportDirectory"
exit $testExitCode
