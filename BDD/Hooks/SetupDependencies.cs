using Microsoft.Extensions.DependencyInjection;
using Reqnroll.Microsoft.Extensions.DependencyInjection;
using Transavia.Web.Tests.Framework.Configuration;
using Transavia.Web.Tests.Framework.Drivers;
using Transavia.Web.Tests.Framework.Pages;
using Transavia.Web.Tests.Framework.Pages.Components;
using Transavia.Web.Tests.Framework.Pages.Global;

namespace Transavia.Web.Tests.BDD.Hooks;

public class SetupDependencies
{
    [ScenarioDependencies]
    public static IServiceCollection CreateServices()
    {
        var services = new ServiceCollection();
        
        services.AddSingleton<AppConfig>(_ => ConfigProvider.Load());
        services.AddSingleton<PlaywrightDriver>();

        services.AddScoped<BrowserSession>(sp => BrowserSession
            .CreateAsync(sp.GetRequiredService<PlaywrightDriver>())
            .GetAwaiter()
            .GetResult());

        services.AddScoped<HomePage>();
        services.AddScoped<CabinAttendantPage>();

        services.AddScoped<MenuNavigation>();
        services.AddScoped<JobAlertForm>();

        return services;
    }
}