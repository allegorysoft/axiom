using System.Collections.Generic;
using System.Text.Json;

namespace Allegory.Axiom.Feature;

public record FeatureValueOutputDto(IEnumerable<FeatureValueOutputItemDto> Values);

public record FeatureValueOutputItemDto(string Name, JsonElement Value);