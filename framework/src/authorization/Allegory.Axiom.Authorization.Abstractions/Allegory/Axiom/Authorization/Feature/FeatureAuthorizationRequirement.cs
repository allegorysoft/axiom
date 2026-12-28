using Microsoft.AspNetCore.Authorization;

namespace Allegory.Axiom.Authorization;

public record FeatureAuthorizationRequirement(string Name) : IAuthorizationRequirement;