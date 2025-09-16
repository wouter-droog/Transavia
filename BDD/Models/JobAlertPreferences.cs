namespace Transavia.Web.Tests.BDD.Models;

public sealed class JobAlertPreferences
{
    public required string Email { get; set; }
    public string? LocationContains { get; set; }
    public string? Department { get; set; }
    public string? Language { get; set; }
    public required bool Consent { get; set; }
}


