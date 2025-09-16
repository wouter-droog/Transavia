using Reqnroll;
using NUnit.Framework;
using Transavia.Web.Tests.BDD.Models;

namespace Transavia.Web.Tests.BDD.Steps;

[Binding]
public sealed class JobAlertSteps
{
    private readonly World.TestWorld _world;
    private readonly World.PageProvider _pp;

    public JobAlertSteps(World.TestWorld world, ScenarioContext scenario)
    {
        _world = world;
        _pp = scenario.Get<World.PageProvider>();
    }

    [When(@"I open the Job Alert form")]
    public async Task WhenIOpenTheJobAlertForm()
    {
        await _pp.Cabin.OpenJobAlertFormAsync();

        await _pp.JobAlertForm.WaitForVisibleAsync();
    }
    
    [When(@"I fill out the Job Alert preferences:")]
    public async Task WhenIFillOutPreferences(Table table)
    {
        var prefs = table.CreateInstance<JobAlertPreferences>();

        await _pp.JobAlertForm.FillEmailAsync(prefs.Email);
        if (prefs.LocationContains != null)
        {
            await _pp.JobAlertForm.SelectPreferredLocationContainingAsync(prefs.LocationContains);
        }
        if (prefs.Department != null)
        {
            await _pp.JobAlertForm.SelectDepartmentAsync(prefs.Department);
        }
        if (prefs.Language != null)
        {
            await _pp.JobAlertForm.SelectPreferredLanguageAsync(prefs.Language);
        }
        await _pp.JobAlertForm.CheckConsentAsync();
    }

    [Then(@"I can see the submit button for the Job Alert form")]
    public async Task ThenISeeSubmitButton()
    {
        await _pp.JobAlertForm.AssertSubmitButtonVisibleAsync();
    }
}