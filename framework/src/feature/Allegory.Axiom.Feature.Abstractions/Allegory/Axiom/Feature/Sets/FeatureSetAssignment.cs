using System;
using System.ComponentModel;

namespace Allegory.Axiom.Feature;

[ImmutableObject(true)]
public sealed record FeatureSetAssignment(
    Guid FeatureSetId,
    DateTime Start,
    DateTime? End = null);