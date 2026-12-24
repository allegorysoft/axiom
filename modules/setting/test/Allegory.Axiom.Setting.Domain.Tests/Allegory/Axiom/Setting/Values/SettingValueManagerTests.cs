using System;
using System.Text.Json;
using System.Threading.Tasks;
using Allegory.Axiom.DependencyInjection;
using Allegory.Axiom.Exceptions;
using Allegory.Axiom.MultiTenancy;
using Allegory.Axiom.Security.Encryption;
using Shouldly;
using Xunit;

namespace Allegory.Axiom.Setting;

public class SettingValueManagerTests : IntegrationTest
{
    private static readonly TenantContext Tenant = new(
        Guid.Parse("11111111-2222-3333-4444-555555555555"), "acme", "ACME");

    protected ISettingValueManager Manager => Service<ISettingValueManager>();
    protected ISettingValueStore Store => Service<ISettingValueStore>();
    protected IStringEncryptionService EncryptionService => Service<IStringEncryptionService>();

    // SetAsync

    [Fact]
    public async Task ShouldStoreValueForContributor()
    {
        await RunInUnitOfWorkAsync(_ => Manager.SetAsync(
            TestContributor.Setting1,
            SettingValueIdentifier.Global,
            "new-global-value"));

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

        await RunInUnitOfWorkAsync(_ => Manager.SetAsync(
            TestContributor.Encrypted,
            SettingValueIdentifier.Global,
            content));

        var stored = await Store.FindAsync(
            TestContributor.Encrypted,
            SettingValueIdentifier.Global);

        stored.ShouldNotBeNull();
        stored.Value.GetString().ShouldNotBe(content); // Stored encrypted

        // Verify it can be decrypted back
        var decrypted = JsonSerializer.Deserialize<string>(EncryptionService.Decrypt(stored!.Value.GetString()!));
        decrypted.ShouldBe(content);
    }

    [Fact]
    public async Task ShouldRemoveValueWhenEqualToFallback()
    {
        // First set a global value
        await RunInUnitOfWorkAsync(_ => Manager.SetAsync(
            TestContributor.Setting1,
            SettingValueIdentifier.Global,
            "global-value"));

        // Then set tenant value to same value with checkFallbackValue=true (default)
        await RunInUnitOfWorkAsync(_ => Manager.SetAsync(
            TestContributor.Setting1,
            SettingValueIdentifier.Tenant(Tenant.Id),
            "global-value"));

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
        await RunInUnitOfWorkAsync(_ => Manager.SetAsync(
            TestContributor.Setting1,
            SettingValueIdentifier.Global,
            "global-value"));

        await RunInUnitOfWorkAsync(_ => Manager.SetAsync(
            TestContributor.Setting1,
            SettingValueIdentifier.Tenant(Tenant.Id),
            "tenant-value"));

        var tenantValue = await Store.FindAsync(
            TestContributor.Setting1,
            SettingValueIdentifier.Tenant(Tenant.Id));
        tenantValue.ShouldNotBeNull();
        tenantValue.Get<string>().ShouldBe("tenant-value");
    }

    [Fact]
    public async Task ShouldSkipFallbackCheckWhenDisabled()
    {
        await RunInUnitOfWorkAsync(_ => Manager.SetAsync(
            TestContributor.Setting1,
            SettingValueIdentifier.Global,
            "global-value"));

        // Explicitly disable fallback check - should store even if equals fallback
        await RunInUnitOfWorkAsync(_ => Manager.SetAsync(
            TestContributor.Setting1,
            SettingValueIdentifier.Tenant(Tenant.Id),
            "global-value",
            checkFallbackValue: false));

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
            await RunInUnitOfWorkAsync(_ => Manager.SetAsync(
                TestContributor.Filtered,
                SettingValueIdentifier.User("user-123"),
                "user-value"));
        });

        exception.Code.ShouldBe(SettingExceptionCodes.ContributorNotAllowed);
    }

    [Fact]
    public async Task ShouldThrowWhenContributorIsDefaultOrConfiguration()
    {
        var exception = await Should.ThrowAsync<BusinessException>(async () =>
        {
            await RunInUnitOfWorkAsync(_ => Manager.SetAsync(
                TestContributor.Setting1,
                new SettingValueIdentifier(DefaultSettingValueContributor.ContributorName, null),
                "default-value"));
        });
        exception.Code.ShouldBe(SettingExceptionCodes.ContributorDoesNotSupportUpdates);

        var exception2 = await Should.ThrowAsync<BusinessException>(async () =>
        {
            await RunInUnitOfWorkAsync(_ => Manager.SetAsync(
                TestContributor.Setting1,
                new SettingValueIdentifier(ISettingValueContributor.Configuration, null),
                "configuration-value"));
        });
        exception2.Code.ShouldBe(SettingExceptionCodes.ContributorDoesNotSupportUpdates);
    }

    [Fact]
    public async Task ShouldRemoveUserValueWhenEqualToGlobalFallback()
    {
        await RunInUnitOfWorkAsync(_ => Manager.SetAsync(
            TestContributor.Setting1,
            SettingValueIdentifier.Global,
            "global-value"));

        await RunInUnitOfWorkAsync(_ => Manager.SetAsync(
            TestContributor.Setting1,
            SettingValueIdentifier.Tenant(Tenant.Id),
            "tenant-value"));

        // Tenant fallback is skipped for a user identifier, so global is compared
        await RunInUnitOfWorkAsync(_ => Manager.SetAsync(
            TestContributor.Setting1,
            SettingValueIdentifier.User("user-123"),
            "global-value"));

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
    public const string Setting1 = "ValueManager.Setting1";
    public const string Setting2 = "ValueManager.Setting2";
    public const string Setting3 = "ValueManager.Setting3";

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