using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using Allegory.Axiom.Validation;

namespace Allegory.Axiom.Feature;

public sealed class FeatureValueInputDto
{
    public required FeatureValueIdentifier Identifier { get; init; }

    public required List<FeatureValueInputItemDto> Features { get; init; } = [];
}

public sealed class FeatureValueInputItemDto
{
    [MaxLength(FeatureDefinitionRecord.MaxNameLength)]
    public required string Name { get; init; }

    [DynamicMaxLength<FeatureValueRecord>(nameof(FeatureValueRecord.MaxValueLength))]
    public JsonElement Value { get; init; }
}