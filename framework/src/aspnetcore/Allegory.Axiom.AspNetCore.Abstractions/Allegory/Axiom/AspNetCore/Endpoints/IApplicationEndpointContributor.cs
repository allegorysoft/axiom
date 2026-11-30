using System.Threading.Tasks;

namespace Allegory.Axiom.AspNetCore;

public interface IApplicationEndpointContributor
{
    Task ContributeAsync(ApplicationEndpointContext context);
}