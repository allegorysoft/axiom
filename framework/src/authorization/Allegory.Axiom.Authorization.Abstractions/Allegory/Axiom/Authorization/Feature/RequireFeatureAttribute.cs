using Microsoft.AspNetCore.Authorization;

namespace Allegory.Axiom.Authorization;

public class RequireFeatureAttribute(string name) :
    AuthorizeAttribute(AuthorizationDefaults.PolicyPrefixes.Feature + name);