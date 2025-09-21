using Reqnroll;
using Transavia.Web.Tests.Framework.Configuration;
using Transavia.Web.Tests.Framework.Browser;

namespace Transavia.Web.Tests.BDD.Hooks;

[Binding]
public sealed class Hooks
{
    private readonly AppConfig _cfg;
    private readonly BrowserSession _session;
    private readonly PlaywrightDriver _driver;

    public Hooks(AppConfig cfg, BrowserSession session, PlaywrightDriver driver)
    {
        _cfg = cfg;
        _session = session;
        _driver = driver;
    }

    [BeforeScenario]
    public async Task BeforeScenario(ScenarioContext scenario)
    {
        if (_cfg.TraceOnFailure)
        {
            await _session.Context.Tracing.StartAsync(new() { Screenshots = true, Snapshots = true, Sources = true });
        }
    }

    [AfterScenario]
    public async Task AfterScenario(ScenarioContext scenario)
    {
        if (_cfg.TraceOnFailure && scenario.TestError is not null)
        {
            var dir = Path.Combine("artifacts", "traces");
            Directory.CreateDirectory(dir);
            var file = Path.Combine(dir, $"{Sanitize(scenario.ScenarioInfo.Title)}.zip");
            await _session.Context.Tracing.StopAsync(new() { Path = file });
        }
    }

    private static string Sanitize(string name)
        => string.Concat(name.Split(Path.GetInvalidFileNameChars()));
}