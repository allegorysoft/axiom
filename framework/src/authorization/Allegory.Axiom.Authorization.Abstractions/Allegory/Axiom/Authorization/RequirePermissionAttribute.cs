using Microsoft.AspNetCore.Authorization;

namespace Allegory.Axiom.Authorization;

public class RequirePermissionAttribute(string name) :
    AuthorizeAttribute(AuthorizationDefaults.PolicyPrefixes.Permission + name);