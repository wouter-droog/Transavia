using Microsoft.Playwright;

namespace Transavia.Web.Tests.Framework.Pages;

public sealed class HomePage
{
    private readonly IPage _page;
    public const string Path = "/";

    public HomePage(IPage page) => _page = page;

    public Task GotoAsync() => _page.GotoAsync(Path);
}