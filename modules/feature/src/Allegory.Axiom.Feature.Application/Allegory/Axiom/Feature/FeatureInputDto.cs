using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using Allegory.Axiom.Validation;

namespace Allegory.Axiom.Feature;

public sealed class FeatureInputLineDto
{
    [MaxLength(FeatureDefinitionRecord.MaxNameLength)]
    public required string Name { get; init; }

    //[DynamicMaxLength(typeof(FeatureValueRecord), nameof(FeatureValueRecord.MaxNameLength))]
    public JsonElement Value { get; init; }
}

public sealed class FeatureInputDto
{
    public required FeatureValueIdentifier Identifier { get; init; }

    public required List<FeatureInputLineDto> Lines { get; init; } = [];
}