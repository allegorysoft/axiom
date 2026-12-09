using Allegory.Axiom.AspNetCore;
using Microsoft.AspNetCore.Mvc;

namespace Allegory.Axiom.Feature;

[ApiController]
[InheritableTags("feature-management")]
public abstract class FeatureControllerBase : ControllerBase;