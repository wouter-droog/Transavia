using Microsoft.Playwright;
using System.Text.RegularExpressions;
using Transavia.Web.Tests.Framework.Pages.Components;
using Transavia.Web.Tests.Framework.Browser;

namespace Transavia.Web.Tests.Framework.Pages;

public sealed class CabinAttendantPage
{
    private readonly IPage _page;
    private const string Path = "/cabin-attendant";
    private ILocator JobAlertButton => _page.Locator("//div[starts-with(@data-scroll-point, 'section-job-alert')]//button");
    public JobAlertForm JobAlertForm { get; }
    
    public CabinAttendantPage(BrowserSession session, JobAlertForm jobAlertForm)
    {
        _page = session.Page;
        JobAlertForm = jobAlertForm;
    }

    public async Task GotoAsync()
    {
        await _page.GotoAsync(Path);
        await _page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
    }
    
    public async Task<bool> IsAtAsync()
    {
        await _page.WaitForURLAsync(new Regex("/cabin-attendant/?(#.*)?$", RegexOptions.IgnoreCase));
        return _page.Url.Contains("/cabin-attendant", StringComparison.OrdinalIgnoreCase);
    }

    public async Task OpenJobAlertFormAsync()
    {
        await JobAlertButton.ClickAsync();
    }
}