namespace Transavia.Web.Tests.Framework.Configuration;

public sealed class AppConfig
{
    public string BaseUrl { get; init; } = "https://werkenbijtransavia.com";
    public bool Headless { get; init; } = true;
    public string Browser { get; init; } = "chromium"; // chromium | firefox | webkit
    public int DefaultTimeoutMs { get; init; } = 10000;
    public bool TraceOnFailure { get; init; } = true;
}