using Xunit;

namespace Allegory.Axiom;

public class SharedIntegrationTest(
    IntegrationTestFixture fixture) :
    SharedIntegrationTest<IntegrationTestFixture>(fixture);

public class SharedIntegrationTest<T>(T fixture) : IClassFixture<T> where T : IntegrationTest
{
    protected T Fixture { get; } = fixture;
}