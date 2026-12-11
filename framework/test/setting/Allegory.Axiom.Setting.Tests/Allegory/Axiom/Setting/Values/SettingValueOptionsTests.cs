using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Threading.Tasks;
using Shouldly;
using Xunit;

namespace Allegory.Axiom.Setting;

public class SettingValueOptionsTests
{
    [Fact]
    public void ShouldHaveEmptyContributorsByDefault()
    {
        var options = new SettingValueOptions();

        options.Contributors.ShouldBeEmpty();
    }

    [Fact]
    public void ShouldAddContributor()
    {
        var options = new SettingValueOptions();
        options.AddContributor<TestContributor>();

        options.Contributors.ShouldContain(typeof(TestContributor));
        options.Contributors.Count.ShouldBe(1);
    }

    [Fact]
    public void ShouldNotAddDuplicateContributor()
    {
        var options = new SettingValueOptions();
        options.AddContributor<TestContributor>();
        options.AddContributor<TestContributor>();

        options.Contributors.Count.ShouldBe(1);
    }

    [Fact]
    public void ShouldAddContributorAtSpecificIndex()
    {
        var options = new SettingValueOptions();
        options.AddContributor<FirstContributor>();
        options.AddContributor<SecondContributor>();
        options.AddContributor<ThirdContributor>(index: 1);

        options.Contributors.ShouldBe([typeof(FirstContributor), typeof(ThirdContributor), typeof(SecondContributor)]);
    }

    [Fact]
    public void ShouldSetContributors()
    {
        var options = new SettingValueOptions();
        options.AddContributor<FirstContributor>();

        options.SetContributor(typeof(SecondContributor), typeof(ThirdContributor));

        options.Contributors.ShouldBe([typeof(SecondContributor), typeof(ThirdContributor)]);
    }

    [Fact]
    public void ShouldThrowWhenSettingNonContributorType()
    {
        var options = new SettingValueOptions();

        Should.Throw<InvalidOperationException>(() =>
            options.SetContributor(typeof(string), typeof(int)));
    }
}

file class TestContributor : NullSettingValueContributorBase
{
    public override string Name => "Test";
}

file class FirstContributor : NullSettingValueContributorBase
{
    public override string Name => "First";
}

file class SecondContributor : NullSettingValueContributorBase
{
    public override string Name => "Second";
}

file class ThirdContributor : NullSettingValueContributorBase
{
    public override string Name => "Third";
}

file abstract class NullSettingValueContributorBase : ISettingValueContributor
{
    public abstract string Name { get; }

    public virtual ValueTask<SettingValue?> FindAsync(SettingDefinition definition) =>
        ValueTask.FromResult<SettingValue?>(null);

    public virtual ValueTask<ImmutableDictionary<string, SettingValue>> FindAsync(
        IReadOnlyCollection<SettingDefinition> definitions) =>
        ValueTask.FromResult(ImmutableDictionary<string, SettingValue>.Empty);

    public virtual ValueTask<SettingValue?> FindAsync(
        SettingDefinition definition,
        SettingValueIdentifier identifier) =>
        ValueTask.FromResult<SettingValue?>(null);

    public virtual ValueTask<ImmutableDictionary<string, SettingValue>> FindAsync(
        IReadOnlyCollection<SettingDefinition> definitions,
        SettingValueIdentifier identifier) =>
        ValueTask.FromResult(ImmutableDictionary<string, SettingValue>.Empty);
}