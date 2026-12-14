\# Unifly Map UI Automation (Reqnroll + Playwright)



Automated end-to-end BDD test suite for the Unifly Demo Map web application, built with \*\*C# (.NET 8)\*\*, \*\*Reqnroll\*\* (Cucumber for .NET), \*\*NUnit\*\*, and \*\*Microsoft Playwright\*\*.



\## Project Structure

\* \*\*`Features/MainPage/`\*\* — Gherkin `.feature` files defining test scenarios (`LanguageSelection.Feature`, `LocationSearch.feature`).

\* \*\*`Pages/`\*\* — Page Object Model (`MainPage.cs`) encapsulating UI locators, browser actions, and network response interception.

\* \*\*`StepDefinitions/MainPage/`\*\* — C# step bindings (`LanguageSwitchSteps.cs`, `LocationSearchSteps.cs`) with UI and API assertions.

\* \*\*`Hooks/`\*\* — Scenario lifecycle management (`Hooks.cs`) handling Playwright browser setup, geolocation permissions, and tag-based filtering.



\## Automated Scenarios

1\. \*\*Language Selection (`@language`, `@localization`, `@smoke`)\*\*

&#x20;  \* Cycles through all supported languages (`Deutsch`, `Español`, `Nederlands`, `English`, `Français`).

&#x20;  \* Intercepts the `/locales/<lang>/\*.json` server response to verify valid translation payloads.

&#x20;  \* Asserts that `<html lang>` and the search input placeholder update to the exact expected translations and persist after a page reload.

2\. \*\*Location Search (`@search`, `@regression`, `@smoke`)\*\*

&#x20;  \* Searches for \*\*Paris\*\* (`PARIS - 0000034 (U\_SPACE)`), clears the selection, and searches for \*\*Port of Antwerp\*\* (`PORT OF ANTWERP - 0000035 (U\_SPACE)`).

&#x20;  \* Intercepts the `/api/map/locations` request to verify exact decimal coordinates (`48.8404, 2.4596` and `51.3019, 4.3043`).

&#x20;  \* Asserts that the selected location name and exact map coordinates (`48° 50′ 25″ N 2° 27′ 35″ E` and `51° 18′ 07″ N 4° 18′ 15″ E`) are displayed in the UI.



\## Prerequisites

\* \[.NET 8.0 SDK](https://microsoft.com)

\* PowerShell (for one-time Playwright browser installation)



\## Setup \& Running Tests

1\. \*\*Restore dependencies and build the solution:\*\*

&#x20;  ```bash

&#x20;  dotnet build

&#x20;  ```

2\. \*\*Install Playwright browsers (one-time setup):\*\*

&#x20;  ```powershell

&#x20;  powershell -ExecutionPolicy Bypass UniflyTask/bin/Debug/net8.0/playwright.ps1 install

&#x20;  ```

3\. \*\*Run all active tests:\*\*

&#x20;  ```bash

&#x20;  dotnet test

&#x20;  ```



\## Running Specific Tags

\* \*\*Via Code (`Hooks/Hooks.cs`):\*\* Comment or uncomment tags inside the `ActiveTags` array in `Hooks.cs` to toggle specific scenarios when clicking \*\*Run All\*\* in Visual Studio Test Explorer.

\* \*\*Via CLI (`dotnet test`):\*\*

&#x20; ```bash

&#x20; dotnet test --filter "TestCategory=language"

&#x20; dotnet test --filter "TestCategory=search"

&#x20; dotnet test --filter "TestCategory=smoke"

&#x20; ```



