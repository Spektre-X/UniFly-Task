Unifly Map UI Automation (Reqnroll and Playwright)

Automated end-to-end BDD test suite for the Unifly Demo Map web application, built with C# (.NET 8), Reqnroll (Cucumber for .NET), NUnit, and Microsoft Playwright.

Project Structure

• Features/MainPage/ - Gherkin feature files defining test scenarios (LanguageSelection.Feature, LocationSearch.feature).

• Pages/ - Page Object Model (MainPage.cs) holding UI locators, browser actions, and network response interception.

• StepDefinitions/MainPage/ - C# step bindings (LanguageSwitchSteps.cs, LocationSearchSteps.cs) with UI and API assertions.

• Hooks/ - Scenario lifecycle management (Hooks.cs) handling Playwright browser setup, geolocation permissions, and tag filtering.

Automated Scenarios

1. Language Selection (@language, @localization, @smoke)
	• Cycles through all supported languages (Deutsch, Espanol, Nederlands, English, Francais).
	• Intercepts the /locales/lang/ JSON server response to confirm valid translation payloads.
	• Checks that the html lang attribute and the search input placeholder update to the expected translations and persist after a page reload.
2. Location Search (@search, @regression, @smoke)
	• Searches for Paris (PARIS - 0000034 (U_SPACE)), clears the selection, and searches for Port of Antwerp (PORT OF ANTWERP - 0000035 (U_SPACE)).
	• Intercepts the /api/map/locations request to confirm exact decimal coordinates (48.8404, 2.4596 and 51.3019, 4.3043).
	• Checks that the selected location name and exact map coordinates appear in the UI.

Prerequisites

• .NET 8.0 SDK
• PowerShell (for one-time Playwright browser installation)

Setup and Running Tests

1. Restore dependencies and build the solution:
dotnet build
2. Install Playwright browsers (one-time setup):
powershell -ExecutionPolicy Bypass UniflyTask/bin/Debug/net8.0/playwright.ps1 install
3. Run all active tests:
dotnet test

Running Specific Tags

• Via Code (Hooks/Hooks.cs): Comment or uncomment tags inside the ActiveTags array in Hooks.cs to toggle specific scenarios when clicking Run All in Visual Studio Test Explorer.
• Via CLI (dotnet test):
dotnet test --filter TestCategory=language
dotnet test --filter TestCategory=search
dotnet test --filter TestCategory=smoke