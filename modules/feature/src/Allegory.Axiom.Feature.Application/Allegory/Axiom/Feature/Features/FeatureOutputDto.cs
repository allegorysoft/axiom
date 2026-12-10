using System.Collections.Generic;
using System.Text.Json;

namespace Allegory.Axiom.Feature;

public sealed record FeatureOutputDto(IEnumerable<FeatureOutputValueDto> Features);

public sealed record FeatureOutputValueDto(string Name, JsonElement Value);