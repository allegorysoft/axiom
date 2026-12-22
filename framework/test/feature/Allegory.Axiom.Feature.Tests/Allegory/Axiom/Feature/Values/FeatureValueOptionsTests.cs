using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Threading.Tasks;
using Shouldly;
using Xunit;

namespace Allegory.Axiom.Feature;

public class FeatureValueOptionsTests
{
    [Fact]
    public void ShouldHaveEmptyContributorsByDefault()
    {
        var options = new FeatureValueOptions();

        options.Contributors.ShouldBeEmpty();
    }

    [Fact]
    public void ShouldAddContributor()
    {
        var options = new FeatureValueOptions();
        options.AddContributor<TestContributor>();

        options.Contributors.ShouldContain(typeof(TestContributor));
        options.Contributors.Count.ShouldBe(1);
    }

    [Fact]
    public void ShouldNotAddDuplicateContributor()
    {
        var options = new FeatureValueOptions();
        options.AddContributor<TestContributor>();
        options.AddContributor<TestContributor>();

        options.Contributors.Count.ShouldBe(1);
    }

    [Fact]
    public void ShouldAddContributorAtSpecificIndex()
    {
        var options = new FeatureValueOptions();
        options.AddContributor<FirstContributor>();
        options.AddContributor<SecondContributor>();
        options.AddContributor<ThirdContributor>(index: 1);

        options.Contributors.ShouldBe([typeof(FirstContributor), typeof(ThirdContributor), typeof(SecondContributor)]);
    }

    [Fact]
    public void ShouldSetContributors()
    {
        var options = new FeatureValueOptions();
        options.AddContributor<FirstContributor>();

        options.SetContributor(typeof(SecondContributor), typeof(ThirdContributor));

        options.Contributors.ShouldBe([typeof(SecondContributor), typeof(ThirdContributor)]);
    }

    [Fact]
    public void ShouldThrowWhenFeatureNonContributorType()
    {
        var options = new FeatureValueOptions();

        Should.Throw<InvalidOperationException>(() =>
            options.SetContributor(typeof(string), typeof(int)));
    }
}

file class TestContributor : NullFeatureValueContributorBase
{
    public override string Name => "Test";
}

file class FirstContributor : NullFeatureValueContributorBase
{
    public override string Name => "First";
}

file class SecondContributor : NullFeatureValueContributorBase
{
    public override string Name => "Second";
}

file class ThirdContributor : NullFeatureValueContributorBase
{
    public override string Name => "Third";
}

abstract file class NullFeatureValueContributorBase : IFeatureValueContributor
{
    public abstract string Name { get; }

    public virtual ValueTask<FeatureValue?> FindAsync(FeatureDefinition definition) =>
        ValueTask.FromResult<FeatureValue?>(null);

    public virtual ValueTask<ImmutableDictionary<string, FeatureValue>> FindAsync(
        IReadOnlyCollection<FeatureDefinition> definitions) =>
        ValueTask.FromResult(ImmutableDictionary<string, FeatureValue>.Empty);

    public virtual ValueTask<FeatureValue?> FindAsync(
        FeatureDefinition definition,
        FeatureValueIdentifier identifier) =>
        ValueTask.FromResult<FeatureValue?>(null);

    public virtual ValueTask<ImmutableDictionary<string, FeatureValue>> FindAsync(
        IReadOnlyCollection<FeatureDefinition> definitions,
        FeatureValueIdentifier identifier) =>
        ValueTask.FromResult(ImmutableDictionary<string, FeatureValue>.Empty);
}