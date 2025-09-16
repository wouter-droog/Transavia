using Microsoft.Playwright;
using Transavia.Web.Tests.Framework.Components;
using Transavia.Web.Tests.Framework.Pages;

namespace Transavia.Web.Tests.BDD.World;

public sealed class PageProvider
{
    private readonly IPage _page;

    public PageProvider(IPage page)
    {
        _page = page;
    }

    private HomePage? _home;
    public HomePage Home => _home ??= new HomePage(_page);

    private MenuNavigation? _menuNav;
    public MenuNavigation MenuNav => _menuNav ??= new MenuNavigation(_page);

    private CabinAttendantPage? _cabin;
    public CabinAttendantPage Cabin => _cabin ??= new CabinAttendantPage(_page);

    private JobAlertForm? _jobAlertForm;
    public JobAlertForm JobAlertForm => _jobAlertForm ??= new JobAlertForm(_page);
}


