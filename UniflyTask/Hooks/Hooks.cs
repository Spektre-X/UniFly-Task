using Microsoft.Playwright;
using Reqnroll;
using Reqnroll.BoDi;

namespace UniflyTask.Hooks;

[Binding]
public class Hooks
{
    private readonly IObjectContainer _container;
    private IPlaywright _playwright = null!;
    private IBrowser _browser = null!;

    public Hooks(IObjectContainer container)
    {
        _container = container;
    }

    [BeforeScenario]
    public async Task BeforeScenario()
    {
        _playwright = await Playwright.CreateAsync();
        _browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Headless = false
        });

        // Automatically allow geolocation so the browser permission popup never appears
        var context = await _browser.NewContextAsync(new BrowserNewContextOptions
        {
            Permissions = new[] { "geolocation" },
            Geolocation = new Geolocation { Latitude = 51.2194f, Longitude = 4.4025f }
        });

        var page = await context.NewPageAsync();
        _container.RegisterInstanceAs(page);
    }

    [AfterScenario]
    public async Task AfterScenario()
    {
        if (_browser != null) await _browser.CloseAsync();
        _playwright?.Dispose();
    }
}
