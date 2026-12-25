using Microsoft.AspNetCore.Authorization;

namespace Allegory.Axiom.Authorization;

public record PermissionAuthorizationRequirement(string Name) : IAuthorizationRequirement;