@echo off
setlocal

cd /d "%~dp0" || exit /b 1

set "ALLURE_RESULTS_DIRECTORY=%CD%\allure-results"
set "ALLURE_REPORT_DIRECTORY=%CD%\Reports\allure-report"
set "TRX_RESULTS_DIRECTORY=%CD%\TestResults"

where allure >nul 2>nul
if errorlevel 1 (
    echo Allure CLI was not found on PATH. Install it before running this file.
    exit /b 1
)

echo Cleaning project...
dotnet clean
if errorlevel 1 exit /b 1

echo Building project...
dotnet build
if errorlevel 1 exit /b 1

echo Running tests...
dotnet test --no-build --results-directory "%TRX_RESULTS_DIRECTORY%" --logger "trx;LogFileName=test-results.trx"
set "TEST_EXIT_CODE=%ERRORLEVEL%"

if not exist "%ALLURE_RESULTS_DIRECTORY%\*-result.json" (
    echo No Allure test results were created.
    exit /b 1
)

echo Generating Allure report...
allure generate "%ALLURE_RESULTS_DIRECTORY%" --clean --single-file --output "%ALLURE_REPORT_DIRECTORY%"
if errorlevel 1 exit /b 1

echo Allure report generated at "%ALLURE_REPORT_DIRECTORY%"
exit /b %TEST_EXIT_CODE%
