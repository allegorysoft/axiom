using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Shouldly;
using Xunit;

namespace Allegory.Axiom.Permission;

public class PermissionDefinitionSynchronizerTests(
    IntegrationTestFixture fixture) :
    SharedIntegrationTest(fixture)
{
    protected PermissionDefinitionSynchronizer Synchronizer => Fixture.Service<PermissionDefinitionSynchronizer>();

    protected IPermissionGroupDefinitionRecordRepository GroupRepository =>
        Fixture.Service<IPermissionGroupDefinitionRecordRepository>();

    protected IPermissionDefinitionRecordRepository DefinitionRepository =>
        Fixture.Service<IPermissionDefinitionRecordRepository>();

    [Fact]
    public async Task ShouldSynchronize()
    {
        await Fixture.RunInUnitOfWorkAsync(async _ =>
        {
            // Clean up existing definitions created by other tests.
            var permissions = await DefinitionRepository.GetListAsync();
            await DefinitionRepository.RemoveRangeAsync(permissions);

            var groups = await GroupRepository.GetListAsync();
            await GroupRepository.RemoveRangeAsync(groups);
        });

        await Fixture.RunInUnitOfWorkAsync(async _ =>
        {
            (await DefinitionRepository.GetListAsync()).ShouldBeEmpty();
            (await GroupRepository.GetListAsync()).ShouldBeEmpty();
        });

        // Definitions are provided by TestPermissionDefinitionContributor
        await Synchronizer.SynchronizeAsync(TestContext.Current.CancellationToken);

        await Fixture.RunInUnitOfWorkAsync(async _ =>
        {
            var groups = await GroupRepository.GetListAsync();
            groups.Select(g => g.Name).ShouldContain(TestPermissionDefinitionContributor.Group1);
            groups.Select(g => g.Name).ShouldContain(TestPermissionDefinitionContributor.Group2);

            var permissions = await DefinitionRepository.GetListAsync();
            var names = permissions.Select(p => p.Name).ToList();
            names.ShouldContain(TestPermissionDefinitionContributor.Read);
            names.ShouldContain(TestPermissionDefinitionContributor.ReadChild);
            names.ShouldContain(TestPermissionDefinitionContributor.Legacy);
            names.ShouldContain(TestPermissionDefinitionContributor.Write);

            var child = permissions.Single(p => p.Name == TestPermissionDefinitionContributor.ReadChild);
            child.GroupName.ShouldBe(TestPermissionDefinitionContributor.Group1);
            child.ParentName.ShouldBe(TestPermissionDefinitionContributor.Read);
        });
    }

    [Fact]
    public async Task ShouldReSynchronize()
    {
        var provider = await Fixture.CreateServiceProviderAsync(postConfigure: b =>
        {
            b.Services.RemoveAll<IPermissionDefinitionContributor>();
        });
        var synchronizer = provider.GetRequiredService<PermissionDefinitionSynchronizer>();
        var groupRepository = provider.GetRequiredService<IPermissionGroupDefinitionRecordRepository>();
        var definitionRepository = provider.GetRequiredService<IPermissionDefinitionRecordRepository>();
        await synchronizer.SynchronizeAsync(TestContext.Current.CancellationToken);

        await Fixture.RunInUnitOfWorkAsync(async _ =>
        {
            var groups = await groupRepository.GetListAsync();
            groups.Select(g => g.Name).ShouldNotContain(PermissionDefinitionContributor.Group);

            var permissions = await definitionRepository.GetListAsync();
            permissions.Select(p => p.Name).ShouldNotContain(PermissionDefinitionContributor.Read);
        });

        await Synchronizer.SynchronizeAsync(TestContext.Current.CancellationToken);

        await Fixture.RunInUnitOfWorkAsync(async _ =>
        {
            var groups = await GroupRepository.GetListAsync();
            groups.Select(g => g.Name).ShouldContain(PermissionDefinitionContributor.Group);

            var permissions = await DefinitionRepository.GetListAsync();
            permissions.Select(p => p.Name).ShouldContain(PermissionDefinitionContributor.Read);
            permissions.Single(p => p.Name == TestPermissionDefinitionContributor.Legacy)
                .IsEnabled.ShouldBeFalse();
        });
    }
}

file class PermissionDefinitionContributor : IPermissionDefinitionContributor
{
    public const string Group = "A.Group";
    public const string Read = "A.Read";

    public void Contribute(PermissionDefinitionContext context)
    {
        context.AddGroup(Group).AddPermission(Read);
    }

    public void PostContribute(PermissionDefinitionContext context)
    {
        context.FindPermission(TestPermissionDefinitionContributor.Legacy)!.IsEnabled = false;
    }
}