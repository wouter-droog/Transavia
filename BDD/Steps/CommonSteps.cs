using Reqnroll;
using Microsoft.Playwright;
using Transavia.Web.Tests.Framework.Configuration;
using Transavia.Web.Tests.Framework.Drivers;

namespace Transavia.Web.Tests.BDD.Steps;

[Binding]
public sealed class CommonSteps
{
    private readonly BrowserSession _session;
    private readonly AppConfig _cfg;

    public CommonSteps(BrowserSession session, AppConfig cfg)
    {
        _session = session;
        _cfg = cfg;
    }

    [Given("cookies are accepted")]
    public async Task GivenCookiesAreAccepted()
    {
        await _session.Context.AddCookiesAsync([
            new Cookie
            {
                Name = "_cs_consent",
                Value = "{%22internal%22:{%22google-analytics%22:true%2C%22careers%22:true%2C%22youtube%22:true%2C%22linkedin%22:true%2C%22indeed%22:true}%2C%22updatedAt%22:%222024-01-12T12:56:12%22}",
                Domain = new Uri(_cfg.BaseUrl).Host,
                Path = "/",
                HttpOnly = false,
                Secure = true,
                SameSite = SameSiteAttribute.Lax
            }
        ]);
    }
}


