using System.Collections.Generic;
using System.Collections.Immutable;
using System.Threading.Tasks;
using Allegory.Axiom.DependencyInjection;

namespace Allegory.Axiom.AspNetCore;

public class ApplicationEndpointManager(
    IEnumerable<IApplicationEndpointContributor> contributors) :
    IApplicationEndpointManager, ISingletonService
{
    protected ImmutableArray<IApplicationEndpointContributor> Contributors { get; } = contributors.ToImmutableArray();

    public virtual async ValueTask<Dictionary<string, object>> HandleAsync()
    {
        var context = new ApplicationEndpointContext();

        foreach (var contributor in Contributors)
        {
            await contributor.ContributeAsync(context);
        }

        return context.Properties;
    }
}