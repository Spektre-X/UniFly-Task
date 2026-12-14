using Microsoft.Playwright;
using NUnit.Framework;
using Reqnroll;
using System.Text.RegularExpressions;

namespace UniflyTask.StepDefinitions.MainPage;

[Binding]
public class LocationSearchSteps
{
    private readonly Pages.MainPage _mainPage;
    private IResponse? _locationApiResponse;

    public LocationSearchSteps(Pages.MainPage mainPage)
    {
        _mainPage = mainPage;
    }

    [When("I search for {string} in the location search field")]
    public async Task WhenISearchForInTheLocationSearchField(string locationQuery)
    {
        await _mainPage.EnterLocationSearchAsync(locationQuery);
    }

    [When("I select the search suggestion containing {string}")]
    public async Task WhenISelectTheSearchSuggestionContaining(string expectedLocation)
    {
        _locationApiResponse = await _mainPage.SelectLocationSuggestionAndCaptureApiAsync(expectedLocation);
    }

    [When("I clear the selected location")]
    public async Task WhenIClearTheSelectedLocation()
    {
        await _mainPage.ClearLocationSearchAsync();
    }

    [Then("the selected location {string} should be displayed in the UI")]
    public async Task ThenTheSelectedLocationShouldBeDisplayedInTheUI(string expectedLocation)
    {
        await Assertions.Expect(_mainPage.SelectedLocationValue)
            .ToContainTextAsync(expectedLocation, new() { IgnoreCase = true });

        string displayedLocation = await _mainPage.GetSelectedLocationTextAsync();
        TestContext.Out.WriteLine($"Selected location displayed in UI: '{displayedLocation}'");

        Assert.That(displayedLocation, Does.Contain(expectedLocation).IgnoreCase);
    }

    [Then("the map should center on exact API coordinates {string} and UI coordinates {string}")]
    public async Task ThenTheMapShouldCenterOnExactCoordinates(string expectedApiCoords, string expectedUiCoords)
    {
        // 1. Verify the /api/map/locations API call received the exact decimal coordinates
        Assert.That(_locationApiResponse, Is.Not.Null, "Expected /api/map/locations response after selecting location.");
        string decodedUrl = Uri.UnescapeDataString(_locationApiResponse!.Url);
        TestContext.Out.WriteLine($"Captured location API URL: {decodedUrl}");

        Assert.That(decodedUrl, Does.Contain($"query={expectedApiCoords}"),
            $"Expected exact API coordinates '{expectedApiCoords}', but got: {decodedUrl}");

        // 2. Build an encoding-safe regex from the expected digits/letters so Playwright auto-waits for the map pan
        string safePattern = Regex.Replace(expectedUiCoords, @"[^\w\s]", ".");
        await Assertions.Expect(_mainPage.DisplayedCoordinates)
            .ToHaveTextAsync(new Regex(safePattern), new() { Timeout = 10000 });

        string actualCoords = (await _mainPage.DisplayedCoordinates.InnerTextAsync()).Trim();
        TestContext.Out.WriteLine($"Map centered at exact UI coordinates: {actualCoords}");

        // 3. Normalize prime symbols (′/″) to standard quotes ('/") for an exact string comparison
        string normalizedActual = actualCoords.Replace('\u2032', '\'').Replace('\u2033', '"');
        string normalizedExpected = expectedUiCoords.Replace('\u2032', '\'').Replace('\u2033', '"');

        if (!normalizedExpected.Contains('\uFFFD'))
        {
            Assert.That(normalizedActual, Is.EqualTo(normalizedExpected));
        }
    }
}
