using Reqnroll;
using NUnit.Framework;
using Transavia.Web.Tests.Framework.Pages;
using Transavia.Web.Tests.Framework.Pages.Global;

namespace Transavia.Web.Tests.BDD.Steps;

[Binding]
public sealed class MenuNavigationSteps
{
    private readonly HomePage _homePage;
    private readonly CabinAttendantPage _cabinAttendantPage;
    private readonly MenuNavigation _menuNavigation;

    public MenuNavigationSteps(MenuNavigation menuNavigation, HomePage homePage, CabinAttendantPage cabinAttendantPage)
    {
        _homePage = homePage;
        _cabinAttendantPage = cabinAttendantPage;
        _menuNavigation = menuNavigation;
    }

    [Given(@"I am on the job page of transavia")]
    public async Task GivenIAmOJobPageOfTransavia()
    {
        await _homePage.GotoAsync();
    }

    [Given("I am on the cabin-attendant page")]
    public async Task GivenIAmOnTheCabinAttendantPage()
    {
        await _cabinAttendantPage.GotoAsync();
    }

    [When(@"I click on menu item Fields")]
    public async Task WhenIClickMenuItemFields()
    {
        await _menuNavigation.OpenFieldsMenuAsync();
    }
    
    [When(@"I click on menu item Cabin")]
    public async Task WhenIClickMenuItemCabin()
    {
        await _menuNavigation.ClickCabinAsync();
    }

    [Then(@"I have reached the cabin-attendant page")]
    public async Task ThenIHaveReachedTheCabinAttendantPage()
    {
        Assert.That(await _cabinAttendantPage.IsAtAsync(), Is.True,
            "Expected to land on the Cabin Attendant page.");
    }
}


