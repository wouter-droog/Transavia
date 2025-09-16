using Microsoft.Playwright;

namespace Transavia.Web.Tests.Framework.Components;

public sealed class MenuNavigation
{
    private readonly IPage _page;
    public MenuNavigation(IPage page) => _page = page;

    private ILocator NavFields => _page.Locator("//button[@id='menu-button--menu-2']");
    private ILocator NavCabin => _page.Locator("//a[@id='option-0--menu--2']");

    public async Task OpenFieldsMenuAsync()
    {
        await NavFields.ClickAsync();
        
        for (int attempt = 0; attempt < 2; attempt++)
        {
            var expandedAttr = await NavFields.GetAttributeAsync("aria-expanded");
            var isExpanded = string.Equals(expandedAttr, "true", StringComparison.OrdinalIgnoreCase);
            if (isExpanded) break;
        
            await NavFields.ClickAsync();
        }

        await NavCabin.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible });
    }
    
    public async Task ClickCabinAsync() => await NavCabin.ClickAsync();
}


