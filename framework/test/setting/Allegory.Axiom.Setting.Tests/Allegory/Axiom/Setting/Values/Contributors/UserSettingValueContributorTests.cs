using System.Security.Claims;
using System.Security.Principal;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Allegory.Axiom.Security.Principal;
using Shouldly;
using Xunit;

namespace Allegory.Axiom.Setting.Values.Contributors;

public class UserSettingValueContributorTests : IClassFixture<IntegrationTestFixture>
{
    private static readonly ClaimsPrincipal User1 = new(new ClaimsIdentity(
    [
        new Claim(ClaimTypes.NameIdentifier, "user-123"),
        new Claim(ClaimTypes.Name, "Test User")
    ]));

    private static readonly ClaimsPrincipal User2 = new(new ClaimsIdentity(
    [
        new Claim(ClaimTypes.NameIdentifier, "user-456"),
        new Claim(ClaimTypes.Name, "Another User")
    ]));

    public UserSettingValueContributorTests(IntegrationTestFixture fixture)
    {
        Store = fixture.Service<ISettingValueStore>();
        ((MockSettingValueStore) Store).Store.Clear();

        Contributor = new UserSettingValueContributor(Store, fixture.Service<IPrincipalAccessor>());
    }

    protected ISettingValueStore Store { get; }
    protected ISettingValueContributor Contributor { get; }

    [Fact]
    public void ShouldExposeCorrectProperties()
    {
        Contributor.Name.ShouldBe(ISettingValueContributor.User);
        Contributor.IsEncrypted.ShouldBeTrue();
    }

    [Fact]
    public async Task ShouldReturnValueFromStoreForCurrentUser()
    {
        var definition = new SettingDefinition("TestSetting");

        await Store.SetAsync(
            "TestSetting",
            new SettingValueIdentifier(ISettingValueContributor.User, User1.Identity!.FindNameIdentifier()),
            new SettingValue(JsonSerializer.SerializeToElement("user-1-value")));

        await Store.SetAsync(
            "TestSetting",
            new SettingValueIdentifier(ISettingValueContributor.User, User2.Identity!.FindNameIdentifier()),
            new SettingValue(JsonSerializer.SerializeToElement("user-2-value")));

        Thread.CurrentPrincipal = User1;
        var result = await Contributor.FindAsync(definition);
        result.ShouldNotBeNull();
        result!.Get<string>().ShouldBe("user-1-value");

        Thread.CurrentPrincipal = User2;
        var result2 = await Contributor.FindAsync(definition);
        result2.ShouldNotBeNull();
        result2.Get<string>().ShouldBe("user-2-value");
    }

    [Fact]
    public async Task ShouldReturnNullWhenStoreHasNoValueForUser()
    {
        var definition = new SettingDefinition("TestSetting");

        Thread.CurrentPrincipal = User1;
        var result = await Contributor.FindAsync(definition);
        result.ShouldBeNull();
    }

    [Fact]
    public async Task ShouldReturnNullWhenSubClaimMissing()
    {
        var definition = new SettingDefinition("TestSetting");
        var userWithoutSub = new ClaimsPrincipal(new ClaimsIdentity([new Claim("name", "No Sub User")]));

        Thread.CurrentPrincipal = userWithoutSub;
        var result = await Contributor.FindAsync(definition);
        result.ShouldBeNull();
    }

    [Fact]
    public async Task ShouldReturnValuesForMultipleSettings()
    {
        var definitions = new[]
        {
            new SettingDefinition("Setting1"),
            new SettingDefinition("Setting2"),
            new SettingDefinition("Setting3")
        };

        await Store.SetAsync(
            "Setting1",
            new SettingValueIdentifier(ISettingValueContributor.User, User1.Identity!.FindNameIdentifier()),
            new SettingValue(JsonSerializer.SerializeToElement("value1")));
        await Store.SetAsync(
            "Setting3",
            new SettingValueIdentifier(ISettingValueContributor.User, User1.Identity!.FindNameIdentifier()),
            new SettingValue(JsonSerializer.SerializeToElement("value3")));

        Thread.CurrentPrincipal = User1;
        var result = await Contributor.FindAsync(definitions);

        result.Count.ShouldBe(2);
        result["Setting1"].ShouldNotBeNull();
        result["Setting1"]!.Get<string>().ShouldBe("value1");
        result["Setting3"]!.Get<string>().ShouldBe("value3");
        result.ShouldNotContainKey("Setting2");
    }
}