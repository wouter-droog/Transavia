using Microsoft.Playwright;
using System.Text.RegularExpressions;
using NUnit.Framework;

namespace Transavia.Web.Tests.Framework.Components;

public sealed class JobAlertForm
{
    public JobAlertForm(IPage page) => _page = page;

    private readonly IPage _page;
    private const string XpathPreferredLocationButton = "//button[starts-with(@id,'input-location')]";
    private const string XpathPreferredDepartmentButton = "//button[starts-with(@id,'input-department')]";
    private const string XpathOption = "/following-sibling::div[1]//ul[@role='listbox']";
    private const string XpathPreferredLocationOption = XpathPreferredLocationButton + XpathOption;
    private const string XpathPreferredDepartmentOption = XpathPreferredDepartmentButton + XpathOption;
    
    private ILocator Dialog => _page.GetByRole(AriaRole.Dialog);
    private ILocator EmailInput => _page.Locator("//form//input[starts-with(@id, 'input-email')]");
    private ILocator PreferredLocation => _page.Locator(XpathPreferredLocationButton);
    private ILocator PreferredDepartment => _page.Locator(XpathPreferredDepartmentButton);

    private ILocator PreferredLanguageRadio => _page.Locator("//form//input[starts-with(@id, 'input-preferredJobAlertLanguage')]");

    private ILocator ConsentCheckbox => _page.GetByTestId("legal-input-field-value-input");

    private ILocator SubmitButton => _page.Locator("//form[@id='job-alert-subscription-form']/button");
    
    public async Task WaitForVisibleAsync()
    {
        await Task.WhenAny(
            Dialog.WaitForAsync(new() { State = WaitForSelectorState.Visible }),
            EmailInput.WaitForAsync(new() { State = WaitForSelectorState.Visible })
        );
    }

    public async Task FillEmailAsync(string email)
    {
        await EmailInput.FillAsync(email);
    }

    public async Task CheckConsentAsync()
    {
        await ConsentCheckbox.ClickAsync(new LocatorClickOptions { Force = true });
    }

    public Task SelectPreferredLocationContainingAsync(string optionText)
        => SelectAllOptionsContainingAsync(PreferredLocation, optionText);

    public Task SelectDepartmentAsync(string optionText)
        => SelectOptionAsync(PreferredDepartment, optionText);

    public async Task SelectPreferredLanguageAsync(string optionText)
    {
        var radioOption = PreferredLanguageRadio.Locator("xpath=following-sibling::label[1]").Filter(new LocatorFilterOptions { 
            HasTextRegex = new Regex(Regex.Escape(optionText), RegexOptions.IgnoreCase) 
        });
        await radioOption.ClickAsync();
    }

    public async Task AssertSubmitButtonVisibleAsync()
    {
        Assert.That(await SubmitButton.IsVisibleAsync(), Is.True,
            "Expected the 'Aanmelden/Subscribe' button to be visible.");
    }
    
    private async Task SelectAllOptionsContainingAsync(ILocator selectLike, string optionText)
    {
        await selectLike.ClickAsync();
        var dropdownOption = await DropdownOptionVissible(XpathPreferredLocationOption);
        var options = dropdownOption.Locator("li").Filter(new LocatorFilterOptions { HasTextRegex = new Regex(Regex.Escape(optionText), RegexOptions.IgnoreCase) });
        
        var count = await options.CountAsync();
        for (int i = 0; i < count; i++)
        {
            await options.Nth(i).ClickAsync();
        }
        
        await selectLike.ClickAsync();
    }

    private async Task SelectOptionAsync(ILocator selectLike, string optionText)
    {
        await selectLike.ClickAsync();
        var dropdownOption = await DropdownOptionVissible(XpathPreferredDepartmentOption);
        var options = dropdownOption.Locator("li").Filter(new LocatorFilterOptions { 
            HasTextRegex = new Regex($"^{Regex.Escape(optionText)}$", RegexOptions.IgnoreCase)
        });
        await options.First.ClickAsync();
        await selectLike.ClickAsync();
    }

        private async Task<ILocator> DropdownOptionVissible(string xpath)
    {
        var dropdownOption = _page.Locator(xpath).First;
        await dropdownOption.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible });
        return dropdownOption;
    }
}