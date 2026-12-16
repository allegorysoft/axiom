using System;
using System.ComponentModel;

namespace Allegory.Axiom.Feature;

[ImmutableObject(true)]
public sealed record FeatureSetAssignment(
    Guid FeatureSetId,
    Guid TenantId,
    DateTime Start,
    DateTime? End = null);