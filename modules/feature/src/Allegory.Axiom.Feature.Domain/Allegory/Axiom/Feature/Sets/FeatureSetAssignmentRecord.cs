using System;
using Allegory.Axiom.Domain.Entities;

namespace Allegory.Axiom.Feature;

public class FeatureSetAssignmentRecord : AggregateRoot<Guid>
{
    public Guid FeatureSetId { get; set; }
    public Guid TenantId { get; init; }
    public DateTime Start { get; set; }
    public DateTime? End { get; set; }
}