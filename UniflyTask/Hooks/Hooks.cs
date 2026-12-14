using Microsoft.Playwright;
using NUnit.Framework;
using Reqnroll;
using Reqnroll.BoDi;

namespace UniflyTask.Hooks;

[Binding]
public class Hooks
{
    // --- COMMENT OUT ANY TAG YOU DO NOT WANT TO RUN ---
    private static readonly string[] ActiveTags =
    {           
        "language",
        "search",
        "smoke",
        "regression",
    };

    private readonly IObjectContainer _container;
    private readonly ScenarioContext _scenarioContext;
    private IPlaywright _playwright = null!;
    private IBrowser _browser = null!;

    public Hooks(IObjectContainer container, ScenarioContext scenarioContext)
    {
        _container = container;
        _scenarioContext = scenarioContext;
    }

    [BeforeScenario(Order = 0)]
    public void CheckActiveTags()
    {
        // If ActiveTags has entries, skip any scenario that doesn't match at least one active tag
        if (ActiveTags.Length > 0)
        {
            var scenarioTags = _scenarioContext.ScenarioInfo.CombinedTags;
            bool isMatch = scenarioTags.Any(tag => ActiveTags.Contains(tag, StringComparer.OrdinalIgnoreCase));

            if (!isMatch)
            {
                Assert.Ignore($"Skipped: Scenario tags [{string.Join(", ", scenarioTags)}] are not in ActiveTags.");
            }
        }
    }

    [BeforeScenario(Order = 1)]
    public async Task BeforeScenario()
    {
        _playwright = await Playwright.CreateAsync();
        _browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Headless = false
        });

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
