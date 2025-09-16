using Microsoft.Extensions.Configuration;

namespace Transavia.Web.Tests.Framework.Configuration;

public static class ConfigProvider
{
    public static AppConfig Load()
    {
        var config = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false)
            .AddEnvironmentVariables(prefix: "TRANSAVIA_")
            .Build();

        var cfg = config.Get<AppConfig>() ?? new AppConfig();
        return cfg;
    }
}