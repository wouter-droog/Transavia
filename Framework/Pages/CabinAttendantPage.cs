using Microsoft.Playwright;
using NUnit.Framework;
using System.Text.RegularExpressions;

namespace Transavia.Web.Tests.Framework.Pages;

public sealed class CabinAttendantPage
{
    private readonly IPage _page;
    private const string Path = "/cabin-attendant";

    public CabinAttendantPage(IPage page) => _page = page;

    public Task GotoAsync() => _page.GotoAsync(Path);

    private ILocator JobAlertButton => _page.Locator("//div[starts-with(@data-scroll-point, 'section-job-alert')]//button");

    public async Task EnsureAtCabinAttendantAsync()
    {
        await _page.WaitForURLAsync(new Regex("/cabin-attendant/?(#.*)?$", RegexOptions.IgnoreCase));
        Assert.That(_page.Url, Does.Contain("/cabin-attendant"),
            "Expected to land on the Cabin Attendant page.");
    }

    public async Task OpenJobAlertFormAsync()
    {
        await JobAlertButton.ClickAsync();
    }
}