using Reqnroll;
using NUnit.Framework;
using Transavia.Web.Tests.BDD.Models;
using Transavia.Web.Tests.Framework.Pages;

namespace Transavia.Web.Tests.BDD.Steps;

[Binding]
public sealed class JobAlertSteps
{
    private readonly CabinAttendantPage _cabinAttendantPage;

    public JobAlertSteps(CabinAttendantPage cabinAttendantPage)
    {
        _cabinAttendantPage = cabinAttendantPage;
    }

    [When(@"I open the Job Alert form")]
    public async Task WhenIOpenTheJobAlertForm()
    {
        await _cabinAttendantPage.OpenJobAlertFormAsync();
        await _cabinAttendantPage.JobAlertForm.WaitForVisibleAsync();
    }
    
    [When(@"I fill out the Job Alert preferences:")]
    public async Task WhenIFillOutPreferences(Table table)
    {
        var prefs = table.CreateInstance<JobAlertPreferences>();

        await _cabinAttendantPage.JobAlertForm.FillEmailAsync(prefs.Email);
        if (prefs.LocationContains != null)
        {
            await _cabinAttendantPage.JobAlertForm.SelectPreferredLocationContainingAsync(prefs.LocationContains);
        }
        if (prefs.Department != null)
        {
            await _cabinAttendantPage.JobAlertForm.SelectDepartmentAsync(prefs.Department);
        }
        if (prefs.Language != null)
        {
            await _cabinAttendantPage.JobAlertForm.SelectPreferredLanguageAsync(prefs.Language);
        }
        if (prefs.Consent)
        {
            await _cabinAttendantPage.JobAlertForm.CheckConsentAsync();
        }
    }

    [Then(@"I can submit the Job Alert preferences")]
    public async Task ThenICanSubmitTheJobAlertPreferences()
    {
        Assert.That(await _cabinAttendantPage.JobAlertForm.IsSubmitButtonVisibleAsync(), Is.True,
            "Expected the 'Aanmelden/Subscribe' button to be visible.");
    }
}