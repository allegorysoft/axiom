using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Threading.Tasks;
using Shouldly;
using Xunit;

namespace Allegory.Axiom.Setting.Values;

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

file class TestContributor : ISettingValueContributor
{
    public string Name => "Test";

    public ValueTask<SettingValue?> FindAsync(SettingDefinition definition) =>
        ValueTask.FromResult<SettingValue?>(null);

    public ValueTask<ImmutableDictionary<string, SettingValue>> FindAsync(
        IReadOnlyCollection<SettingDefinition> definitions) =>
        ValueTask.FromResult(ImmutableDictionary<string, SettingValue>.Empty);
}

file class FirstContributor : ISettingValueContributor
{
    public string Name => "First";

    public ValueTask<SettingValue?> FindAsync(SettingDefinition definition) =>
        ValueTask.FromResult<SettingValue?>(null);

    public ValueTask<ImmutableDictionary<string, SettingValue>> FindAsync(
        IReadOnlyCollection<SettingDefinition> definitions) =>
        ValueTask.FromResult(ImmutableDictionary<string, SettingValue>.Empty);
}

file class SecondContributor : ISettingValueContributor
{
    public string Name => "Second";

    public ValueTask<SettingValue?> FindAsync(SettingDefinition definition) =>
        ValueTask.FromResult<SettingValue?>(null);

    public ValueTask<ImmutableDictionary<string, SettingValue>> FindAsync(
        IReadOnlyCollection<SettingDefinition> definitions) =>
        ValueTask.FromResult(ImmutableDictionary<string, SettingValue>.Empty);
}

file class ThirdContributor : ISettingValueContributor
{
    public string Name => "Third";

    public ValueTask<SettingValue?> FindAsync(SettingDefinition definition) =>
        ValueTask.FromResult<SettingValue?>(null);

    public ValueTask<ImmutableDictionary<string, SettingValue>> FindAsync(
        IReadOnlyCollection<SettingDefinition> definitions) =>
        ValueTask.FromResult(ImmutableDictionary<string, SettingValue>.Empty);
}