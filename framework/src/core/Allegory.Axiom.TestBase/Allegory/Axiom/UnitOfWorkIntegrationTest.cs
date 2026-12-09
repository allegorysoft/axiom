using System.Threading.Tasks;
using Allegory.Axiom.UnitOfWork;
using Xunit;

namespace Allegory.Axiom;

public class UnitOfWorkIntegrationTest(
    IntegrationTestFixture fixture,
    UnitOfWorkOptions? options = null) :
    UnitOfWorkIntegrationTest<IntegrationTestFixture>(fixture, options);

public class UnitOfWorkIntegrationTest<T> :
    SharedIntegrationTest<T>, IAsyncLifetime
    where T : IntegrationTest
{
    protected UnitOfWorkIntegrationTest(
        T fixture,
        UnitOfWorkOptions? options = null) : base(fixture)
    {
        UnitOfWorkManager = fixture.Service<IUnitOfWorkManager>();
        UnitOfWork = UnitOfWorkManager.Begin(options, cancellationToken: TestContext.Current.CancellationToken);
    }

    protected IUnitOfWorkManager UnitOfWorkManager { get; }
    protected IUnitOfWork UnitOfWork { get; }

    public virtual ValueTask InitializeAsync() => ValueTask.CompletedTask;

    public virtual async ValueTask DisposeAsync()
    {
        if (UnitOfWork.State == UnitOfWorkState.Started)
        {
            await UnitOfWork.TryCompleteAsync();
        }

        await UnitOfWork.DisposeAsync();
    }
}