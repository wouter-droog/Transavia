using Reqnroll;
using Microsoft.Playwright;

namespace Transavia.Web.Tests.BDD.Steps;

[Binding]
public sealed class MenuNavigationSteps
{
    private readonly World.TestWorld _world;
    private readonly World.PageProvider _pp;

    public MenuNavigationSteps(World.TestWorld world, ScenarioContext scenario)
    {
        _world = world;
        _pp = scenario.Get<World.PageProvider>();
    }

    [Given(@"I am on the job page of transavia")]
    public async Task GivenIAmOJobPageOfTransavia()
    {
        await _pp.Home.GotoAsync();
        await _world.Page!.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
    }

    [Given("I am on the cabin-attendant page")]
    public async Task GivenIAmOnTheCabinAttendantPage()
    {
        await _pp.Cabin.GotoAsync();
    }

    [When(@"I click on menu item Fields")]
    public async Task WhenIClickMenuItemFields()
    {
        await _pp.MenuNav.OpenFieldsMenuAsync();
    }
    
    [When(@"I click on menu item Cabin")]
    public async Task WhenIClickMenuItemCabin()
    {
        await _pp.MenuNav.ClickCabinAsync();
    }

    [Then(@"I have reached the cabin-attendant page")]
    public async Task ThenIHaveReachedTheCabinAttendantPage()
    {
        await _pp.Cabin.EnsureAtCabinAttendantAsync();
    }
}


