using Reqnroll;
using Microsoft.Playwright;
using Transavia.Web.Tests.BDD.World;
using Transavia.Web.Tests.Framework.Configuration;

namespace Transavia.Web.Tests.BDD.Steps;

[Binding]
public sealed class CommonSteps
{
    private readonly TestWorld _world;
    private readonly AppConfig _cfg;

    public CommonSteps(TestWorld world)
    {
        _world = world;
        _cfg = ConfigProvider.Load();
    }

    [Given("cookies are accepted")]
    public async Task GivenCookiesAreAccepted()
    {
        // Adjust cookie name/value/path/domain as needed for your site
        await _world.Context!.AddCookiesAsync(new[]
        {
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
        });
    }
}


