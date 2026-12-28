using System;
using System.Collections.Concurrent;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;

namespace Allegory.Axiom.Authorization;

public class AxiomAuthorizationPolicyProvider(
    IOptions<AuthorizationOptions> options) :
    DefaultAuthorizationPolicyProvider(options)
{
    protected ConcurrentDictionary<string, Task<AuthorizationPolicy?>> Policies { get; } = new(StringComparer.Ordinal);

    public override Task<AuthorizationPolicy?> GetPolicyAsync(string policyName)
    {
        if (Policies.TryGetValue(policyName, out var cachedPolicy))
        {
            return cachedPolicy;
        }

        if (policyName.StartsWith(AuthorizationDefaults.PolicyPrefixes.Feature))
        {
            return Policies.GetOrAdd(
                policyName,
                static (_, featureName) => Task.FromResult<AuthorizationPolicy?>(
                    new AuthorizationPolicyBuilder()
                        .AddRequirements(new FeatureAuthorizationRequirement(featureName))
                        .Build()),
                policyName[AuthorizationDefaults.PolicyPrefixes.Feature.Length..]);
        }

        if (policyName.StartsWith(AuthorizationDefaults.PolicyPrefixes.Permission))
        {
            return Policies.GetOrAdd(
                policyName,
                static (_, permissionName) => Task.FromResult<AuthorizationPolicy?>(
                    new AuthorizationPolicyBuilder()
                        .AddRequirements(new PermissionAuthorizationRequirement(permissionName))
                        .Build()),
                policyName[AuthorizationDefaults.PolicyPrefixes.Permission.Length..]);
        }

        return base.GetPolicyAsync(policyName);
    }
}