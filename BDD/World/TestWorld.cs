using Microsoft.Playwright;

namespace Transavia.Web.Tests.BDD.World;

public sealed class TestWorld : IAsyncDisposable
{
    public IBrowserContext? Context { get; set; }
    public IPage? Page { get; set; }

    public async ValueTask DisposeAsync()
    {
        if (Page is not null) await Page.CloseAsync();
        if (Context is not null) await Context.CloseAsync();
    }
}