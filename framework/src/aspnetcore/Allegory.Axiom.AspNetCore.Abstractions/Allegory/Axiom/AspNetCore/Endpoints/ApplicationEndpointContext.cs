using System.Collections.Generic;

namespace Allegory.Axiom.AspNetCore;

public class ApplicationEndpointContext
{
    public Dictionary<string, object> Properties { get; } = new();
}