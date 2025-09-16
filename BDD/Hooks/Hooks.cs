using Reqnroll;
using Transavia.Web.Tests.Framework.Configuration;
using Transavia.Web.Tests.Framework.Drivers;

namespace Transavia.Web.Tests.BDD.Hooks;

[Binding]
public sealed class Hooks
{
    private static PlaywrightDriver? _driver;
    private static AppConfig? _cfg;

    private readonly World.TestWorld _world;

    public Hooks(World.TestWorld world) => _world = world;

    [BeforeTestRun]
    public static void BeforeTestRun()
    {
        Environment.SetEnvironmentVariable("PLAYWRIGHT_SKIP_BROWSER_DOWNLOAD", "1");
        _cfg = ConfigProvider.Load();
        _driver = new PlaywrightDriver(_cfg);
    }

    [AfterTestRun]
    public static async Task AfterTestRun()
    {
        if (_driver is not null) await _driver.DisposeAsync();
    }

    [BeforeScenario]
    public async Task BeforeScenario(ScenarioContext scenario)
    {
        var context = await _driver!.NewContextAsync();
        if (_cfg!.TraceOnFailure)
        {
            await context.Tracing.StartAsync(new() { Screenshots = true, Snapshots = true, Sources = true });
        }
        var page = await context.NewPageAsync();
        _world.Context = context;
        _world.Page = page;

        scenario.Set(new World.PageProvider(page));
    }

    [AfterScenario]
    public async Task AfterScenario(ScenarioContext scenario)
    {
        if (_cfg!.TraceOnFailure && scenario.TestError is not null && _world.Context is not null)
        {
            var dir = Path.Combine("artifacts", "traces");
            Directory.CreateDirectory(dir);
            var file = Path.Combine(dir, $"{Sanitize(scenario.ScenarioInfo.Title)}.zip");
            await _world.Context.Tracing.StopAsync(new() { Path = file });
        }

        await _world.DisposeAsync();
    }

    private static string Sanitize(string name)
        => string.Concat(name.Split(Path.GetInvalidFileNameChars()));
}