using Microsoft.Playwright;
using Transavia.Web.Tests.Framework.Drivers;

namespace Transavia.Web.Tests.Framework.Pages;

public sealed class HomePage
{
    private readonly IPage _page;
    public const string Path = "/";

    public HomePage(BrowserSession session) => _page = session.Page;

    public async Task GotoAsync()
    {
        await _page.GotoAsync(Path);
        await _page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
    }
}