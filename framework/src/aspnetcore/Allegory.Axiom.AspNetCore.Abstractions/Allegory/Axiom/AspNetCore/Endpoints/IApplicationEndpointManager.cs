using System.Collections.Generic;
using System.Threading.Tasks;

namespace Allegory.Axiom.AspNetCore;

public interface IApplicationEndpointManager
{
    ValueTask<Dictionary<string, object>> HandleAsync();
}