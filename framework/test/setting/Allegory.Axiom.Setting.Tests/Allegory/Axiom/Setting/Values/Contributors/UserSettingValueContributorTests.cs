using System;
using System.Security.Claims;
using System.Security.Principal;
using System.Threading;
using System.Threading.Tasks;
using Allegory.Axiom.Security.Principal;
using Shouldly;
using Xunit;

namespace Allegory.Axiom.Setting.Values.Contributors;

public class UserSettingValueContributorTests : SharedIntegrationTest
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

    public UserSettingValueContributorTests(IntegrationTestFixture fixture) : base(fixture)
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
            SettingValueIdentifier.User(User1.Identity!.GetNameIdentifier()),
            SettingValue.Create("user-1-value"));

        await Store.SetAsync(
            "TestSetting",
            SettingValueIdentifier.User(User2.Identity!.GetNameIdentifier()),
            SettingValue.Create("user-2-value"));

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

        var userId = User1.Identity!.GetNameIdentifier();
        var identifier = SettingValueIdentifier.User(userId);

        await Store.SetAsync("Setting1", identifier, SettingValue.Create("value1"));
        await Store.SetAsync("Setting3", identifier, SettingValue.Create("value3"));

        Thread.CurrentPrincipal = User1;
        var result = await Contributor.FindAsync(definitions);

        result.Count.ShouldBe(2);
        result["Setting1"]!.Get<string>().ShouldBe("value1");
        result["Setting3"]!.Get<string>().ShouldBe("value3");
        result.ShouldNotContainKey("Setting2");
    }

    [Fact]
    public async Task ShouldReturnValueForSpecifiedUserIdentifier()
    {
        var definition = new SettingDefinition("TestSetting");

        await Store.SetAsync(
            "TestSetting",
            SettingValueIdentifier.User("user-123"),
            SettingValue.Create("explicit-user-value"));

        var result = await Contributor.FindAsync(definition, SettingValueIdentifier.User("user-123"));

        result.ShouldNotBeNull();
        result.Get<string>().ShouldBe("explicit-user-value");
    }

    [Fact]
    public async Task ShouldReturnNullWhenIdentifierIsNotUser()
    {
        var definition = new SettingDefinition("TestSetting");

        await Store.SetAsync(
            "TestSetting",
            SettingValueIdentifier.User("user-123"),
            SettingValue.Create("user-value"));

        await Store.SetAsync(
            "TestSetting",
            SettingValueIdentifier.Global,
            SettingValue.Create("global-value"));

        (await Contributor.FindAsync(definition, SettingValueIdentifier.Tenant(Guid.NewGuid()))).ShouldBeNull();
        (await Contributor.FindAsync(definition, SettingValueIdentifier.Global)).ShouldBeNull();
    }

    [Fact]
    public async Task ShouldThrowWhenUserIdentifierHasNoKey()
    {
        var definition = new SettingDefinition("TestSetting");

        await Should.ThrowAsync<ArgumentNullException>(async () =>
            await Contributor.FindAsync(
                definition,
                new SettingValueIdentifier(ISettingValueContributor.User, null)));
    }

    [Fact]
    public async Task ShouldReturnValuesForMultipleSettingsWithIdentifier()
    {
        var definitions = new[]
        {
            new SettingDefinition("Setting1"),
            new SettingDefinition("Setting2"),
            new SettingDefinition("Setting3")
        };

        await Store.SetAsync(
            "Setting1",
            SettingValueIdentifier.User("user-123"),
            SettingValue.Create("value1"));

        await Store.SetAsync(
            "Setting3",
            SettingValueIdentifier.User("user-123"),
            SettingValue.Create("value3"));

        var result = await Contributor.FindAsync(
            definitions,
            SettingValueIdentifier.User("user-123"));

        result.Count.ShouldBe(2);
        result["Setting1"].Get<string>().ShouldBe("value1");
        result["Setting3"].Get<string>().ShouldBe("value3");
        result.ShouldNotContainKey("Setting2");
    }

    [Fact]
    public async Task ShouldReturnEmptyForMultipleSettingsWhenIdentifierIsNotUser()
    {
        var definitions = new[]
        {
            new SettingDefinition("Setting1"),
            new SettingDefinition("Setting2")
        };

        await Store.SetAsync(
            "Setting1",
            SettingValueIdentifier.User("user-123"),
            SettingValue.Create("value1"));

        var result = await Contributor.FindAsync(definitions, SettingValueIdentifier.Global);

        result.ShouldBeEmpty();
    }
}