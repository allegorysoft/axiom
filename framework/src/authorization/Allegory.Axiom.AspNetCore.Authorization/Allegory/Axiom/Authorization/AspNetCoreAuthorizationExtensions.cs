using Microsoft.AspNetCore.Builder;

namespace Allegory.Axiom.Authorization;

public static class AspNetCoreAuthorizationExtensions
{
    extension<TBuilder>(TBuilder builder) where TBuilder : IEndpointConventionBuilder
    {
        public TBuilder RequireFeature(string name)
        {
            return builder.RequireAuthorization(AuthorizationDefaults.PolicyPrefixes.Feature + name);
        }

        public TBuilder RequirePermission(string name)
        {
            return builder.RequireAuthorization(AuthorizationDefaults.PolicyPrefixes.Permission + name);
        }
    }
}