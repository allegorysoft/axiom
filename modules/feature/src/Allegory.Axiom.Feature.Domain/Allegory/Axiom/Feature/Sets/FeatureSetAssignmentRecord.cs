using System;
using Allegory.Axiom.Domain.Entities;

namespace Allegory.Axiom.Feature;

public class FeatureSetAssignmentRecord : AggregateRoot<Guid>
{
    public Guid FeatureSetId { get; set; }
    public Guid TenantId { get; init; }

    public DateTime Start
    {
        get;
        set => field = ToUtc(value);
    }

    public DateTime? End
    {
        get;
        set => field = value is null ? null : ToUtc(value.Value);
    }

    protected static DateTime ToUtc(DateTime value)
    {
        return value.Kind switch
        {
            DateTimeKind.Utc => value,
            DateTimeKind.Local => value.ToUniversalTime(),
            _ => DateTime.SpecifyKind(value, DateTimeKind.Utc)
        };
    }
}