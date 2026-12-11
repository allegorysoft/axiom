using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

namespace Allegory.Axiom.Feature;

public class ConfigurationFeatureValueContributor(IConfiguration configuration) : IFeatureValueContributor
{
    public const string Section = "Axiom:Features:";

    public string Name => IFeatureValueContributor.Configuration;
    protected IConfiguration Configuration { get; } = configuration;
    protected ConcurrentDictionary<string, FeatureValue?> Values { get; } = new();

    public virtual ValueTask<FeatureValue?> FindAsync(FeatureDefinition definition)
    {
        return new ValueTask<FeatureValue?>(GetValue(definition));
    }

    public virtual ValueTask<ImmutableDictionary<string, FeatureValue>> FindAsync(
        IReadOnlyCollection<FeatureDefinition> definitions)
    {
        var builder = ImmutableDictionary.CreateBuilder<string, FeatureValue>();

        foreach (var definition in definitions)
        {
            var value = GetValue(definition);
            if (value is not null)
            {
                builder.Add(definition.Name, value);
            }
        }

        return new ValueTask<ImmutableDictionary<string, FeatureValue>>(builder.ToImmutable());
    }

    public virtual ValueTask<FeatureValue?> FindAsync(
        FeatureDefinition definition,
        FeatureValueIdentifier identifier)
    {
        return FindAsync(definition);
    }

    public virtual ValueTask<ImmutableDictionary<string, FeatureValue>> FindAsync(
        IReadOnlyCollection<FeatureDefinition> definitions,
        FeatureValueIdentifier identifier)
    {
        return FindAsync(definitions);
    }

    protected virtual FeatureValue? GetValue(FeatureDefinition definition)
    {
        return Values.GetOrAdd(
            definition.Name,
            static (d, instance) =>
            {
                var result = instance.GetJsonElement($"{Section}{d}");
                return result.HasValue ? new FeatureValue(result.Value) : null;
            },
            this);
    }

    protected virtual JsonElement? GetJsonElement(string key)
    {
        var section = Configuration.GetSection(key);

        if (!section.Exists())
        {
            return null;
        }

        return JsonSerializer.SerializeToElement(ConvertSection(section));
    }

    protected virtual object? ConvertSection(IConfigurationSection section)
    {
        var children = section.GetChildren().ToArray();

        if (children.Length == 0)
        {
            return ParsePrimitive(section.Value);
        }

        if (IsSequentialArray(children, out var orderedChildren))
        {
            return orderedChildren
                .Select(ConvertSection)
                .ToArray();
        }

        return children.ToDictionary(
            x => x.Key,
            ConvertSection);
    }

    protected virtual object? ParsePrimitive(string? value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return null;
        }

        if (bool.TryParse(value, out var boolResult))
        {
            return boolResult;
        }

        return value;
    }

    protected virtual bool IsSequentialArray(
        IConfigurationSection[] children,
        out IConfigurationSection[] orderedChildren)
    {
        var indexed = new (int Index, IConfigurationSection Section)[children.Length];

        for (var i = 0; i < children.Length; i++)
        {
            if (!int.TryParse(children[i].Key, out var index) || index < 0)
            {
                orderedChildren = [];
                return false;
            }

            indexed[i] = (index, children[i]);
        }

        Array.Sort(indexed, static (a, b) => a.Index.CompareTo(b.Index));

        for (var i = 0; i < indexed.Length; i++)
        {
            if (indexed[i].Index != i)
            {
                orderedChildren = [];
                return false;
            }
        }

        orderedChildren = indexed.Select(x => x.Section).ToArray();
        return true;
    }
}