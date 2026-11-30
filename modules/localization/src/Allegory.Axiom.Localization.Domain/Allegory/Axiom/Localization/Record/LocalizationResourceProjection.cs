using System.Collections.Generic;

namespace Allegory.Axiom.Localization;

public class LocalizationResourceProjection
{
    public string Name { get; init; } = null!;
    public string DefaultCulture { get; init; } = null!;
    public IReadOnlyList<string> Cultures { get; init; } = null!;
}