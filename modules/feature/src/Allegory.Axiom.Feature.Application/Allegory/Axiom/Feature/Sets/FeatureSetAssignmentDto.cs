using System;

namespace Allegory.Axiom.Feature;

public record FeatureSetAssignmentDto(
    Guid FeatureSetId,
    DateTime Start,
    DateTime? End = null);