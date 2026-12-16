using System.Collections.Generic;
using System.Text.Json;

namespace Allegory.Axiom.Feature;

public sealed record FeatureValueOutputDto(IEnumerable<FeatureValueOutputItemDto> Features);

public sealed record FeatureValueOutputItemDto(string Name, JsonElement Value);