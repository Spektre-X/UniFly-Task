using Microsoft.Playwright;

namespace UniflyTask.Pages;

public class MainPage
{
    private readonly IPage _page;
    private const string BaseUrl = "https://map.uniflydemo47-iat.unifly.tech/";
    private readonly HashSet<string> _loadedLocales = new(StringComparer.OrdinalIgnoreCase) { "en" };

    // Locators
    public ILocator HtmlElement => _page.Locator("html");
    public ILocator SearchPlaceholder => _page.Locator("[data-test='locationSearch'] .rs-select__placeholder");
    private ILocator LanguageDropdownControl => _page.Locator("[data-test='language-select.value']");
    private ILocator LanguageOption(string safePrefix) =>
        _page.Locator("[data-test='language-select'] .rs-select__option", new() { HasText = safePrefix });

    private ILocator LocationSearchInput => _page.Locator("[data-test='locationSearch.input']");
    private ILocator LocationSearchSuggestions => _page.Locator("[data-test='locationSearch'] .rs-select__option");
    public ILocator SelectedLocationValue => _page.Locator("[data-test='locationSearch'] .rs-select__single-value");
    public ILocator DisplayedCoordinates => _page.Locator(".c-location-coordinates");

    private ILocator ClearLocationButton => _page.Locator("[data-test='locationSearch.indicator.clear']");
    
    public MainPage(IPage page)
    {
        _page = page;
    }

    public async Task NavigateAsync()
    {
        await _page.GotoAsync(BaseUrl, new PageGotoOptions
        {
            WaitUntil = WaitUntilState.DOMContentLoaded
        });
        await SearchPlaceholder.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 20000 });
    }

    public async Task ReloadAsync()
    {
        await _page.ReloadAsync(new PageReloadOptions
        {
            WaitUntil = WaitUntilState.DOMContentLoaded
        });
        await SearchPlaceholder.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 20000 });
    }

    public async Task<string> GetSearchPlaceholderTextAsync()
    {
        return (await SearchPlaceholder.InnerTextAsync()).Trim();
    }

    public async Task<IResponse?> SelectLanguageAndCaptureResponseAsync(string targetLanguage, string expectedLocaleCode)
    {
        await LanguageDropdownControl.ClickAsync();

        string safePrefix = targetLanguage.Length >= 4 ? targetLanguage[..4] : targetLanguage;

        if (_loadedLocales.Contains(expectedLocaleCode))
        {
            await LanguageOption(safePrefix).ClickAsync();
            return null;
        }

        var response = await _page.RunAndWaitForResponseAsync(async () =>
        {
            await LanguageOption(safePrefix).ClickAsync();
        },
        res => (res.Status == 200 || res.Status == 304) &&
               res.Url.Contains($"/locales/{expectedLocaleCode}/", StringComparison.OrdinalIgnoreCase) &&
               res.Url.Contains(".json", StringComparison.OrdinalIgnoreCase));

        _loadedLocales.Add(expectedLocaleCode);
        return response;
    }

    public async Task EnterLocationSearchAsync(string query)
    {
        await LocationSearchInput.ClickAsync();
        await LocationSearchInput.PressSequentiallyAsync(query, new() { Delay = 10 });
    }

    public async Task<IResponse> SelectLocationSuggestionAndCaptureApiAsync(string expectedLocationText)
    {
        var matchingOption = LocationSearchSuggestions
            .Filter(new() { HasText = expectedLocationText })
            .First;

        await matchingOption.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 15000 });

        // Wait specifically for the coordinate lookup (?c=en&query=48.8404%2C2.4596), ignoring text autocomplete calls (?query=Pa)
        return await _page.RunAndWaitForResponseAsync(async () =>
        {
            await matchingOption.ClickAsync();
        },
        response => response.Status == 200 &&
                    response.Url.Contains("/api/map/locations", StringComparison.OrdinalIgnoreCase) &&
                    (response.Url.Contains("%2C", StringComparison.OrdinalIgnoreCase) || response.Url.Contains(",")));
    }

    public async Task<string> GetSelectedLocationTextAsync()
    {
        await SelectedLocationValue.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 10000 });
        return (await SelectedLocationValue.InnerTextAsync()).Trim();
    }
    public async Task ClearLocationSearchAsync()
    {
        if (await ClearLocationButton.IsVisibleAsync())
        {
            await ClearLocationButton.ClickAsync();
            await SearchPlaceholder.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 10000 });
        }
    }
}
