using Allegory.Axiom.Validation;

namespace Allegory.Axiom.Feature;

public class FeatureSetCreateUpdateDto
{
    [DynamicMaxLength<FeatureSetRecord>(nameof(FeatureSetRecord.MaxNameLength))]
    public required string Name { get; init; }
}