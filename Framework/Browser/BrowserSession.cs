using Microsoft.Playwright;

namespace Transavia.Web.Tests.Framework.Browser;

public sealed class BrowserSession : IAsyncDisposable, IDisposable
{
    public IBrowserContext Context { get; }
    public IPage Page { get; }

    private bool _disposed;

    private BrowserSession(IBrowserContext context, IPage page)
    {
        Context = context;
        Page = page;
    }

    public static async Task<BrowserSession> CreateAsync(PlaywrightDriver driver)
    {
        var context = await driver.NewContextAsync();
        var page = await context.NewPageAsync();
        return new BrowserSession(context, page);
    }

    public async ValueTask DisposeAsync()
    {
        if (_disposed) return;

        try
        {
            await Page.CloseAsync();
        }
        catch
        {
            // ignore dispose exceptions
        }

        try
        {
            await Context.DisposeAsync();
        }
        catch
        {
            // ignore dispose exceptions
        }
        
        _disposed = true;
    }

    public void Dispose()
    {
        // Ensure async disposal path is executed even if container calls synchronous Dispose
        DisposeAsync().AsTask().GetAwaiter().GetResult();
    }
}


