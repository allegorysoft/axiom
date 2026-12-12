using System;
using System.Security.Claims;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Allegory.Axiom.DependencyInjection;
using Allegory.Axiom.Exceptions;
using Allegory.Axiom.MultiTenancy;
using Allegory.Axiom.Security.Encryption;
using Shouldly;
using Xunit;

namespace Allegory.Axiom.Setting;

public class SettingValueManagerTests(
    IntegrationTestFixture fixture) :
    SharedIntegrationTest(fixture),
    IDisposable
{
    private static readonly TenantContext Tenant = new(
        Guid.Parse("11111111-2222-3333-4444-555555555555"), "acme", "ACME");

    private static readonly ClaimsPrincipal User = new(new ClaimsIdentity(
    [
        new Claim(ClaimTypes.NameIdentifier, "user-123"),
        new Claim(ClaimTypes.Name, "Test User")
    ]));

    protected ISettingValueManager Manager => Fixture.Service<ISettingValueManager>();
    protected ISettingValueStore Store => Fixture.Service<ISettingValueStore>();
    protected IStringEncryptionService EncryptionService => Fixture.Service<IStringEncryptionService>();
    protected ITenantContextAccessor TenantContextAccessor => Fixture.Service<ITenantContextAccessor>();

    public void Dispose() => ((MockSettingValueStore) Store).Store.Clear();

    // FindAsync (Single) 

    [Fact]
    public async Task ShouldReturnValueFromHighestPriorityContributor()
    {
        // User -> Tenant -> Global -> Configuration -> Definition.Default

        await Store.SetAsync(
            TestContributor.Setting1,
            SettingValueIdentifier.User("user-123"),
            SettingValue.Create("user-value"));

        await Store.SetAsync(
            TestContributor.Setting1,
            SettingValueIdentifier.Tenant(Tenant.Id),
            SettingValue.Create("tenant-value"));

        await Store.SetAsync(
            TestContributor.Setting1,
            SettingValueIdentifier.Global,
            SettingValue.Create("global-value"));

        TenantContextAccessor.Set(Tenant);
        Thread.CurrentPrincipal = User;

        var result = await Manager.FindAsync<string>(TestContributor.Setting1);
        result.ShouldBe("user-value");
    }

    [Fact]
    public async Task ShouldFallBackToNextContributorWhenHigherReturnsNull()
    {
        await Store.SetAsync(
            TestContributor.Setting1,
            SettingValueIdentifier.User("user-123"),
            SettingValue.Create("user-value"));

        await Store.SetAsync(
            TestContributor.Setting1,
            SettingValueIdentifier.Tenant(Tenant.Id),
            SettingValue.Create("tenant-value"));

        await Store.SetAsync(
            TestContributor.Setting1,
            SettingValueIdentifier.Global,
            SettingValue.Create("global-value"));

        TenantContextAccessor.Set(Tenant);
        // No user

        var result = await Manager.FindAsync<string>(TestContributor.Setting1);
        result.ShouldBe("tenant-value");
    }

    [Fact]
    public async Task ShouldReturnDefaultValueWhenContributorHasNoValue()
    {
        var result = await Manager.FindAsync<string>(TestContributor.Default);

        result.ShouldBe("default-value");
    }

    [Fact]
    public async Task ShouldRespectContributorFiltering()
    {
        // Setting only allows Tenant and Global, not User

        var definition = await Fixture.Service<ISettingDefinitionStore>().GetAsync(TestContributor.Filtered);
        definition.Contributors.ShouldContain(ISettingValueContributor.Tenant);
        definition.Contributors.ShouldContain(ISettingValueContributor.Global);
        definition.Contributors.ShouldNotContain(ISettingValueContributor.User);

        await Store.SetAsync(
            TestContributor.Filtered,
            SettingValueIdentifier.User("user-123"),
            SettingValue.Create("user-value"));

        await Store.SetAsync(
            TestContributor.Filtered,
            SettingValueIdentifier.Tenant(Tenant.Id),
            SettingValue.Create("tenant-value"));

        TenantContextAccessor.Set(Tenant);
        Thread.CurrentPrincipal = User;

        var result = await Manager.FindAsync<string>(TestContributor.Filtered);
        result.ShouldBe("tenant-value"); // User value ignored, Tenant wins
    }

    [Fact]
    public async Task ShouldDecryptWhenDefinitionAndContributorAreEncrypted()
    {
        const string content = "secret-password";

        var json = JsonSerializer.Serialize(content);
        await Store.SetAsync(
            TestContributor.Encrypted,
            SettingValueIdentifier.Global,
            SettingValue.Create(EncryptionService.Encrypt(json)));

        var result = await Manager.FindAsync<string>(TestContributor.Encrypted);

        result.ShouldBe(content);
    }

    [Fact]
    public async Task ShouldNotDecryptWhenDefinitionNotEncrypted()
    {
        const string content = "not-secret";

        var json = JsonSerializer.Serialize(content);
        var encrypted = EncryptionService.Encrypt(json);

        // Setting is not encrypted, but value was stored encrypted (shouldn't happen in practice)
        await Store.SetAsync(
            TestContributor.Plain,
            SettingValueIdentifier.Global,
            SettingValue.Create(encrypted));

        var result = await Manager.FindAsync<string>(TestContributor.Plain);

        result.ShouldBe(encrypted); // Returns encrypted value as-is
    }

    [Fact]
    public async Task ShouldReturnValueAsIsWhenContributorNotEncrypted()
    {
        var definition = await Fixture.Service<ISettingDefinitionStore>().GetAsync(TestContributor.Encrypted);
        definition.IsEncrypted.ShouldBeTrue();

        var result = await Manager.FindAsync<string>(TestContributor.Encrypted);

        result.ShouldBe(definition.DefaultValue!.Get<string>()); // Returns default value as-is
    }

    [Fact]
    public async Task ShouldSupportComplexObjects()
    {
        var config = new SmtpSetting("smtp.example.com", 587, true, new SmtpChildSetting("child", 123));

        await Manager.SetAsync(
            TestContributor.Smtp,
            SettingValueIdentifier.Global,
            config);

        var result = await Manager.FindAsync<SmtpSetting>(TestContributor.Smtp);
        result.ShouldNotBeNull();
        result!.Host.ShouldBe("smtp.example.com");
        result.Port.ShouldBe(587);
        result.UseSsl.ShouldBeTrue();
        result.Child.Name.ShouldBe("child");
        result.Child.Port.ShouldBe(123);
    }

    [Fact]
    public async Task ShouldThrowWhenSettingNotDefined()
    {
        var result = await Should.ThrowAsync<NotFoundException>(async () =>
        {
            await Manager.FindAsync<string>("NonExistentSetting");
        });

        result.Code.ShouldBe(SettingExceptionCodes.DefinitionNotFound);
    }

    [Fact]
    public async Task ShouldThrowWhenValueDoesNotExist()
    {
        var result = await Should.ThrowAsync<NotFoundException>(async () =>
        {
            await Manager.GetAsync(TestContributor.Setting1);
        });

        result.Code.ShouldBe(SettingExceptionCodes.ValueNotFound);
    }

    // FindAsync (IEnumerable)

    [Fact]
    public async Task ShouldReturnValuesForMultipleSettings()
    {
        await Store.SetAsync(
            TestContributor.Setting1,
            SettingValueIdentifier.Global,
            SettingValue.Create("value-a"));

        await Store.SetAsync(
            TestContributor.Setting2,
            SettingValueIdentifier.Global,
            SettingValue.Create("value-b"));

        var result = await Manager.FindAsync(
        [
            TestContributor.Setting1, TestContributor.Setting2, TestContributor.Setting3, "NonExistent"
        ]);

        result.Count.ShouldBe(3);
        result[TestContributor.Setting1].ShouldNotBeNull();
        result[TestContributor.Setting1]!.Get<string>().ShouldBe("value-a");
        result[TestContributor.Setting2]!.Get<string>().ShouldBe("value-b");
        result[TestContributor.Setting3].ShouldBeNull();
        result.ShouldNotContainKey("NonExistent");
    }

    [Fact]
    public async Task ShouldRespectContributorPriorityAcrossAllSettings()
    {
        await Store.SetAsync(
            TestContributor.Setting1,
            SettingValueIdentifier.User("user-123"),
            SettingValue.Create("user-a"));

        await Store.SetAsync(
            TestContributor.Setting1,
            SettingValueIdentifier.Tenant(Tenant.Id),
            SettingValue.Create("tenant-a"));

        await Store.SetAsync(
            TestContributor.Setting2,
            SettingValueIdentifier.Tenant(Tenant.Id),
            SettingValue.Create("tenant-b"));

        TenantContextAccessor.Set(Tenant);
        Thread.CurrentPrincipal = User;

        var result = await Manager.FindAsync(new[] {TestContributor.Setting1, TestContributor.Setting2});
        result[TestContributor.Setting1]!.Get<string>().ShouldBe("user-a"); // User wins
        result[TestContributor.Setting2]!.Get<string>().ShouldBe("tenant-b"); // Tenant wins (no user value)
    }

    [Fact]
    public async Task ShouldDecryptEncryptedSettings()
    {
        const string content = "secret-password";

        var json = JsonSerializer.Serialize(content);
        await Store.SetAsync(
            TestContributor.Encrypted,
            SettingValueIdentifier.Global,
            SettingValue.Create(EncryptionService.Encrypt(json)));

        var result = await Manager.FindAsync([TestContributor.Encrypted, TestContributor.Default]);

        result[TestContributor.Encrypted]!.Get<string>().ShouldBe(content);
        result[TestContributor.Default]!.Get<string>().ShouldBe("default-value");
    }

    // FindAsync (Single) (identifier)

    [Fact]
    public async Task ShouldStartFromSpecifiedIdentifierAndIgnoreHigherPriorityContributors()
    {
        await Store.SetAsync(
            TestContributor.Setting1,
            SettingValueIdentifier.User("user-123"),
            SettingValue.Create("user-value"));

        await Store.SetAsync(
            TestContributor.Setting1,
            SettingValueIdentifier.Tenant(Tenant.Id),
            SettingValue.Create("tenant-value"));

        await Store.SetAsync(
            TestContributor.Setting1,
            SettingValueIdentifier.Global,
            SettingValue.Create("global-value"));

        TenantContextAccessor.Set(Tenant);
        Thread.CurrentPrincipal = User;

        var result = await Manager.FindAsync(
            TestContributor.Setting1,
            SettingValueIdentifier.Tenant(Tenant.Id));

        result.ShouldNotBeNull();
        result.Get<string>().ShouldBe("tenant-value"); // User value ignored, Tenant wins
    }

    [Fact]
    public async Task ShouldFallBackToNextContributorWhenIdentifierHasNoValue()
    {
        await Store.SetAsync(
            TestContributor.Setting1,
            SettingValueIdentifier.Global,
            SettingValue.Create("global-value"));

        var result = await Manager.FindAsync(
            TestContributor.Setting1,
            SettingValueIdentifier.Tenant(Tenant.Id));

        result.ShouldNotBeNull();
        result.Get<string>().ShouldBe("global-value");
    }

    [Fact]
    public async Task ShouldFallBackToDefaultValueWhenIdentifierChainHasNoValue()
    {
        var result = await Manager.FindAsync(
            TestContributor.Default,
            SettingValueIdentifier.Tenant(Tenant.Id));

        result.ShouldNotBeNull();
        result.Get<string>().ShouldBe("default-value");

        var withoutDefault = await Manager.FindAsync(
            TestContributor.Setting1,
            SettingValueIdentifier.Tenant(Tenant.Id));

        withoutDefault.ShouldBeNull();
    }

    [Fact]
    public async Task ShouldSkipTenantFallbackWhenIdentifierIsUser()
    {
        await Store.SetAsync(
            TestContributor.Setting1,
            SettingValueIdentifier.Tenant(Tenant.Id),
            SettingValue.Create("tenant-value"));

        await Store.SetAsync(
            TestContributor.Setting1,
            SettingValueIdentifier.Global,
            SettingValue.Create("global-value"));

        var result = await Manager.FindAsync(
            TestContributor.Setting1,
            SettingValueIdentifier.User("user-123"));

        result.ShouldNotBeNull();
        result.Get<string>().ShouldBe("global-value"); // Tenant is ambiguous for a user identifier
    }

    // FindAsync (IEnumerable) (identifier)

    [Fact]
    public async Task ShouldReturnValuesWithIdentifier()
    {
        await Store.SetAsync(
            TestContributor.Setting1,
            SettingValueIdentifier.Tenant(Tenant.Id),
            SettingValue.Create("tenant-value"));

        await Store.SetAsync(
            TestContributor.Setting2,
            SettingValueIdentifier.Global,
            SettingValue.Create("global-value"));

        var definitionStore = Fixture.Service<ISettingDefinitionStore>();
        var definitions = new[]
        {
            await definitionStore.GetAsync(TestContributor.Setting1),
            await definitionStore.GetAsync(TestContributor.Setting2),
            await definitionStore.GetAsync(TestContributor.Setting3)
        };

        var result = await Manager.FindAsync(definitions, SettingValueIdentifier.Tenant(Tenant.Id));

        result.Count.ShouldBe(3);
        result[TestContributor.Setting1]!.Get<string>().ShouldBe("tenant-value");
        result[TestContributor.Setting2]!.Get<string>().ShouldBe("global-value");
        result[TestContributor.Setting3].ShouldBeNull();
    }

    [Fact]
    public async Task ShouldDecryptWhenFallingBackWithIdentifier()
    {
        const string content = "secret-password";

        var json = JsonSerializer.Serialize(content);
        await Store.SetAsync(
            TestContributor.Encrypted,
            SettingValueIdentifier.Global,
            SettingValue.Create(EncryptionService.Encrypt(json)));

        var result = await Manager.FindAsync(
            TestContributor.Encrypted,
            SettingValueIdentifier.Tenant(Tenant.Id));

        result.ShouldNotBeNull();
        result!.Get<string>().ShouldBe(content);
    }

    // SetAsync

    [Fact]
    public async Task ShouldStoreValueForContributor()
    {
        await Manager.SetAsync(
            TestContributor.Setting1,
            SettingValueIdentifier.Global,
            "new-global-value");

        var stored = await Store.FindAsync(
            TestContributor.Setting1,
            SettingValueIdentifier.Global);

        stored.ShouldNotBeNull();
        stored.Get<string>().ShouldBe("new-global-value");
    }

    [Fact]
    public async Task ShouldEncryptWhenDefinitionAndContributorAreEncrypted()
    {
        const string content = "secret-value";

        await Manager.SetAsync(
            TestContributor.Encrypted,
            SettingValueIdentifier.Global,
            content);

        var stored = await Store.FindAsync(
            TestContributor.Encrypted,
            SettingValueIdentifier.Global);

        stored.ShouldNotBeNull();
        stored!.Value.GetString().ShouldNotBe(content); // Stored encrypted

        // Verify it can be decrypted back
        var decrypted = JsonSerializer.Deserialize<string>(EncryptionService.Decrypt(stored!.Value.GetString()!));
        decrypted.ShouldBe(content);
    }

    [Fact]
    public async Task ShouldRemoveValueWhenEqualToFallback()
    {
        // First set a global value
        await Manager.SetAsync(
            TestContributor.Setting1,
            SettingValueIdentifier.Global,
            "global-value");

        // Then set tenant value to same value with checkFallbackValue=true (default)
        await Manager.SetAsync(
            TestContributor.Setting1,
            SettingValueIdentifier.Tenant(Tenant.Id),
            "global-value");

        // Tenant value should be removed (falls back to global)
        var tenantValue = await Store.FindAsync(
            TestContributor.Setting1,
            SettingValueIdentifier.Tenant(Tenant.Id));
        tenantValue.ShouldBeNull();

        // Global value should still exist
        var globalValue = await Store.FindAsync(
            TestContributor.Setting1,
            SettingValueIdentifier.Global);
        globalValue.ShouldNotBeNull();
        globalValue!.Get<string>().ShouldBe("global-value");
    }

    [Fact]
    public async Task ShouldStoreValueWhenItDiffersFromFallbackValue()
    {
        await Manager.SetAsync(
            TestContributor.Setting1,
            SettingValueIdentifier.Global,
            "global-value");

        await Manager.SetAsync(
            TestContributor.Setting1,
            SettingValueIdentifier.Tenant(Tenant.Id),
            "tenant-value");

        var tenantValue = await Store.FindAsync(
            TestContributor.Setting1,
            SettingValueIdentifier.Tenant(Tenant.Id));
        tenantValue.ShouldNotBeNull();
        tenantValue!.Get<string>().ShouldBe("tenant-value");
    }

    [Fact]
    public async Task ShouldSkipFallbackCheckWhenDisabled()
    {
        await Manager.SetAsync(
            TestContributor.Setting1,
            SettingValueIdentifier.Global,
            "global-value");

        // Explicitly disable fallback check - should store even if equals fallback
        await Manager.SetAsync(
            TestContributor.Setting1,
            SettingValueIdentifier.Tenant(Tenant.Id),
            "global-value",
            checkFallbackValue: false);

        var tenantValue = await Store.FindAsync(
            TestContributor.Setting1,
            SettingValueIdentifier.Tenant(Tenant.Id));
        tenantValue.ShouldNotBeNull();
        tenantValue.Get<string>().ShouldBe("global-value");
    }

    [Fact]
    public async Task ShouldThrowWhenContributorIsNotAllowed()
    {
        // FilteredSetting only allows Tenant and Global, not User
        var exception = await Should.ThrowAsync<BusinessException>(async () =>
        {
            await Manager.SetAsync(
                TestContributor.Filtered,
                SettingValueIdentifier.User("user-123"),
                "user-value");
        });

        exception.Code.ShouldBe(SettingExceptionCodes.ContributorNotAllowed);
    }

    [Fact]
    public async Task ShouldThrowWhenContributorIsDefaultOrConfiguration()
    {
        var exception = await Should.ThrowAsync<BusinessException>(async () =>
        {
            await Manager.SetAsync(
                TestContributor.Setting1,
                new SettingValueIdentifier(DefaultSettingValueContributor.ContributorName, null),
                "default-value");
        });
        exception.Code.ShouldBe(SettingExceptionCodes.ContributorDoesNotSupportUpdates);

        var exception2 = await Should.ThrowAsync<BusinessException>(async () =>
        {
            await Manager.SetAsync(
                TestContributor.Setting1,
                new SettingValueIdentifier(ISettingValueContributor.Configuration, null),
                "configuration-value");
        });
        exception2.Code.ShouldBe(SettingExceptionCodes.ContributorDoesNotSupportUpdates);
    }

    [Fact]
    public async Task ShouldRemoveUserValueWhenEqualToGlobalFallback()
    {
        await Manager.SetAsync(
            TestContributor.Setting1,
            SettingValueIdentifier.Global,
            "global-value");

        await Manager.SetAsync(
            TestContributor.Setting1,
            SettingValueIdentifier.Tenant(Tenant.Id),
            "tenant-value");

        // Tenant fallback is skipped for a user identifier, so global is compared
        await Manager.SetAsync(
            TestContributor.Setting1,
            SettingValueIdentifier.User("user-123"),
            "global-value");

        var userValue = await Store.FindAsync(
            TestContributor.Setting1,
            SettingValueIdentifier.User("user-123"));
        userValue.ShouldBeNull();

        var tenantValue = await Store.FindAsync(
            TestContributor.Setting1,
            SettingValueIdentifier.Tenant(Tenant.Id));
        tenantValue.ShouldNotBeNull();
        tenantValue!.Get<string>().ShouldBe("tenant-value");

        var globalValue = await Store.FindAsync(
            TestContributor.Setting1,
            SettingValueIdentifier.Global);
        globalValue.ShouldNotBeNull();
        globalValue!.Get<string>().ShouldBe("global-value");
    }
}

[Dependency<ISettingDefinitionContributor>]
file class TestContributor : ISettingDefinitionContributor, ISingletonService
{
    public const string Setting1 = "Setting1";
    public const string Setting2 = "Setting2";
    public const string Setting3 = "Setting3";

    public const string Encrypted = "EncryptedSetting";
    public const string Plain = "PlainSetting";
    public const string Default = "DefaultSetting";
    public const string Filtered = "FilteredSetting";
    public const string Smtp = "SMTP";

    public void Contribute(SettingDefinitionContext context)
    {
        context.Add(
            new SettingDefinition(Setting1),
            new SettingDefinition(Setting2),
            new SettingDefinition(Setting3),
            SettingDefinition.Create(Encrypted, "default-encrypted-value", isEncrypted: true),
            new SettingDefinition(Plain),
            SettingDefinition.Create(Default, "default-value"),
            new SettingDefinition(
                Filtered,
                isEncrypted: false,
                contributors: [ISettingValueContributor.Tenant, ISettingValueContributor.Global]),
            new SettingDefinition(Smtp, isEncrypted: false));
    }
}

file record SmtpSetting(string Host, int Port, bool UseSsl, SmtpChildSetting Child);

file record SmtpChildSetting(string Name, int Port);