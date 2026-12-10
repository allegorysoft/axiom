using Allegory.Axiom.AspNetCore;
using Microsoft.AspNetCore.Mvc;

namespace Allegory.Axiom.Feature;

[ApiController]
[ParentTag("feature-management", "Feature Management")]
public abstract class FeatureControllerBase : ControllerBase;