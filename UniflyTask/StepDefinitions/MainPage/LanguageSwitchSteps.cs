using Microsoft.Playwright;
using NUnit.Framework;
using Reqnroll;
using System.Text.Json;

namespace UniflyTask.StepDefinitions.MainPage;

[Binding]
public class LanguageSwitchSteps
{
    private readonly Pages.MainPage _mainPage;

    public LanguageSwitchSteps(Pages.MainPage mainPage)
    {
        _mainPage = mainPage;
    }

    [Given("I open the Unifly map application")]
    public async Task GivenIOpenTheUniflyMapApplication()
    {
        await _mainPage.NavigateAsync();
    }

    [When("I switch through each language and verify the server response and search placeholder:")]
    public async Task WhenISwitchThroughEachLanguageAndVerify(Table table)
    {
        foreach (var row in table.Rows)
        {
            string targetLanguage = row["Language"];
            string expectedLocaleCode = row["LocaleCode"];
            string expectedPlaceholder = row["ExpectedPlaceholder"];

            // 1. Select the language and capture the /locales/<lang>/*.json server response (null if cached in memory)
            var response = await _mainPage.SelectLanguageAndCaptureResponseAsync(targetLanguage, expectedLocaleCode);

            // 2. Verify the server response reflects the selected language and contains valid translation data
            if (response != null)
            {
                Assert.That(response.Url, Does.Contain($"/locales/{expectedLocaleCode}/").IgnoreCase);

                var jsonBody = await response.TextAsync();
                using var doc = JsonDocument.Parse(jsonBody);
                Assert.That(doc.RootElement.EnumerateObject().Any(), Is.True,
                    $"Server returned an empty JSON payload for '{targetLanguage}' ({expectedLocaleCode}).");
            }

            // 3. Verify the root <html lang="..."> attribute updated to match the selected language
            await Assertions.Expect(_mainPage.HtmlElement).ToHaveAttributeAsync("lang", expectedLocaleCode);

            // 4. Verify that the search field placeholder matches the exact expected text for this language
            await Assertions.Expect(_mainPage.SearchPlaceholder).ToHaveTextAsync(expectedPlaceholder);

            string actualPlaceholder = await _mainPage.GetSearchPlaceholderTextAsync();
            TestContext.Out.WriteLine($"[{expectedLocaleCode}] Verified exact placeholder: '{actualPlaceholder}'");
        }
    }

    [Then("the selected language {string} with placeholder {string} should persist after reloading the page")]
    public async Task ThenTheSelectedLanguageShouldPersistAfterReloadingThePage(string expectedLocaleCode, string expectedPlaceholder)
    {
        await _mainPage.ReloadAsync();

        await Assertions.Expect(_mainPage.HtmlElement).ToHaveAttributeAsync("lang", expectedLocaleCode);
        await Assertions.Expect(_mainPage.SearchPlaceholder).ToHaveTextAsync(expectedPlaceholder);
    }
}
