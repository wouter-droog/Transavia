using Microsoft.Playwright;
using Transavia.Web.Tests.Framework.Browser;

namespace Transavia.Web.Tests.Framework.Pages.Global;

public sealed class MenuNavigation
{
    private readonly IPage _page;
    public MenuNavigation(BrowserSession session) => _page = session.Page;

    private ILocator NavFields => _page.Locator("//button[@id='menu-button--menu-2']");
    private ILocator NavCabin => _page.Locator("//a[@id='option-0--menu--2']");

    public async Task OpenFieldsMenuAsync()
    {
        await NavFields.ClickAsync();
        
        for (int attempt = 0; attempt < 2; attempt++)
        {
            await Task.Delay(100);
            var expandedAttr = await NavFields.GetAttributeAsync("aria-expanded");
            var isExpanded = string.Equals(expandedAttr, "true", StringComparison.OrdinalIgnoreCase);
            if (isExpanded) break;
        
            await NavFields.ClickAsync();
        }

        await NavCabin.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible });
    }
    
    public async Task ClickCabinAsync() => await NavCabin.ClickAsync();
}


