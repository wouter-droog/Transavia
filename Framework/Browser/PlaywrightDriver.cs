using Microsoft.Playwright;
using Transavia.Web.Tests.Framework.Configuration;

namespace Transavia.Web.Tests.Framework.Browser;

public sealed class PlaywrightDriver : IAsyncDisposable
{
    private readonly AppConfig _cfg;
    private IPlaywright? _playwright;
    private IBrowser? _browser;

    public PlaywrightDriver(AppConfig cfg)
    {
        _cfg = cfg;
    }

    public async Task<IBrowserContext> NewContextAsync()
    {
        _playwright ??= await Playwright.CreateAsync();
        _browser ??= await CreateBrowserAsync(_playwright, _cfg);

        var context = await _browser.NewContextAsync(new BrowserNewContextOptions
        {
            BaseURL = _cfg.BaseUrl,
            ViewportSize = new() { Width = 1366, Height = 900 }
        });

        context.SetDefaultTimeout(_cfg.DefaultTimeoutMs);
        return context;
    }

    private static async Task<IBrowser> CreateBrowserAsync(IPlaywright pw, AppConfig cfg)
        => cfg.Browser.ToLowerInvariant() switch
        {
            "firefox" => await pw.Firefox.LaunchAsync(new BrowserTypeLaunchOptions { Headless = cfg.Headless }),
            "webkit"  => await pw.Webkit.LaunchAsync(new BrowserTypeLaunchOptions  { Headless = cfg.Headless }),
            _         => await pw.Chromium.LaunchAsync(new BrowserTypeLaunchOptions{ Headless = cfg.Headless }),
        };

    public async ValueTask DisposeAsync()
    {
        if (_browser is not null) await _browser.DisposeAsync();
        _playwright?.Dispose();
    }
}