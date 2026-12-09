using System;
using System.Linq;
using System.Threading.Tasks;
using Allegory.Axiom.Exceptions;
using Allegory.Axiom.MultiTenancy;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using NSubstitute;
using Shouldly;
using Xunit;

namespace Allegory.Axiom.EventBus.Distributed;

public class DistributedEventProcessorTests(
    DistributedEventProcessorFixture fixture) : 
    SharedIntegrationTest<DistributedEventProcessorFixture>(fixture)
{
    protected DistributedEventProcessor Processor => Fixture.Service<DistributedEventProcessor>();
    protected ITenantContextAccessor TenantContextAccessor => Fixture.Service<ITenantContextAccessor>();

    protected EventQueueEntry Entry => Fixture.Service<DistributedEventHandlerManager>()
        .Queues.Single().Value
        .Events[typeof(TestEvent).FullName!];

    [Fact]
    public async Task ShouldTrackPendingProcessesWhileInFlight()
    {
        var pendingCounter = await Processor.ProcessAsync(
            new DistributedEventProcessContext(
                "test-queue",
                Entry,
                Guid.NewGuid(),
                new TestEvent(),
                CancellationToken: TestContext.Current.CancellationToken));

        Processor.Pending.ShouldBe(1);
        await pendingCounter.DisposeAsync();
        Processor.Pending.ShouldBe(0);
    }

    [Fact]
    public async Task ShouldDecrementPendingProcessWhenHandlerThrows()
    {
        await Should.ThrowAsync<InvalidCastException>(async () =>
        {
            await Processor.ProcessAsync(
                new DistributedEventProcessContext(
                    "test-queue",
                    Entry,
                    Guid.NewGuid(),
                    1,
                    CancellationToken: TestContext.Current.CancellationToken));
        });

        Processor.Pending.ShouldBe(0);
    }

    [Fact]
    public async Task ShouldSetTenantContextWhenTenantIdProvided()
    {
        var handler = Fixture.Service<EventHandler1>();

        await using var counter = await Processor.ProcessAsync(
            new DistributedEventProcessContext(
                "test-queue",
                Entry,
                Guid.NewGuid(),
                new TestEvent(),
                TenantId: Fixture.Tenant1.Id,
                CancellationToken: TestContext.Current.CancellationToken));

        handler.CapturedTenantId.ShouldBe(Fixture.Tenant1.Id);
    }

    [Fact]
    public async Task ShouldLeaveTenantContextNullWhenNoTenantIdProvided()
    {
        var handler = Fixture.Service<EventHandler1>();

        await using var counter = await Processor.ProcessAsync(
            new DistributedEventProcessContext(
                "test-queue",
                Entry,
                Guid.NewGuid(),
                new TestEvent(),
                TenantId: null,
                CancellationToken: TestContext.Current.CancellationToken));

        handler.CapturedTenantId.ShouldBeNull();
    }

    [Fact]
    public async Task ShouldClearTenantContextAfterProcessingCompletes()
    {
        var handler = Fixture.Service<EventHandler1>();

        await using var counter = await Processor.ProcessAsync(
            new DistributedEventProcessContext(
                "test-queue",
                Entry,
                Guid.NewGuid(),
                new TestEvent(),
                TenantId: Fixture.Tenant1.Id,
                CancellationToken: TestContext.Current.CancellationToken));

        handler.CapturedTenantId.ShouldBe(Fixture.Tenant1.Id);
        // Assert ambient context doesn't leak past this processing call
        TenantContextAccessor.Current.ShouldBeNull();
    }

    [Fact]
    public async Task ShouldNotLeakTenantContextBetweenSequentialProcessCalls()
    {
        var handler = Fixture.Service<EventHandler1>();

        await using (await Processor.ProcessAsync(
                   new DistributedEventProcessContext(
                       "test-queue",
                       Entry,
                       Guid.NewGuid(),
                       new TestEvent(),
                       TenantId: Fixture.Tenant1.Id,
                       CancellationToken: TestContext.Current.CancellationToken)))
        {
        }

        handler.CapturedTenantId.ShouldBe(Fixture.Tenant1.Id);

        await using var counter = await Processor.ProcessAsync(
            new DistributedEventProcessContext(
                "test-queue",
                Entry,
                Guid.NewGuid(),
                new TestEvent(),
                TenantId: null,
                CancellationToken: TestContext.Current.CancellationToken));

        handler.CapturedTenantId.ShouldBeNull();
    }

    [Fact]
    public async Task ShouldThrowWhenSpecifiedTenantIdNotFoundInStore()
    {
        var exception = await Should.ThrowAsync<NotFoundException>(async () =>
        {
            await using var counter = await Processor.ProcessAsync(
                new DistributedEventProcessContext(
                    "test-queue",
                    Entry,
                    Guid.NewGuid(),
                    new TestEvent(),
                    TenantId: Guid.NewGuid(),
                    CancellationToken: TestContext.Current.CancellationToken));
        });

        exception.Code.ShouldBe(MultiTenancyExceptionCodes.TenantNotFound);
    }
}

public class DistributedEventProcessorFixture : IntegrationTest
{
    public TenantContext Tenant1 { get; } = new(Guid.NewGuid(), "t-1", "T-1");

    protected override Task ConfigureAsync(IHostApplicationBuilder builder)
    {
        var fakeTenantStore = Substitute.For<ITenantStore>();
        fakeTenantStore.FindAsync(Tenant1.Id).Returns(Tenant1);
        builder.Services.Replace(ServiceDescriptor.Singleton(fakeTenantStore));

        return Task.CompletedTask;
    }
}

file class TestEvent();

file class EventHandler1(ITenantContextAccessor accessor) : IDistributedEventHandler<TestEvent>
{
    public Guid? CapturedTenantId { get; protected set; }

    public Task HandleAsync(TestEvent payload)
    {
        CapturedTenantId = accessor.Current?.Id;

        return Task.CompletedTask;
    }
}