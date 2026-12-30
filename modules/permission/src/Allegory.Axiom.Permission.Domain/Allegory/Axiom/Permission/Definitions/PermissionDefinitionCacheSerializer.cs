using System.Buffers;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Caching.Hybrid;

namespace Allegory.Axiom.Permission.Domain.Definitions;

public class PermissionDefinitionCacheSerializer : IHybridCacheSerializer<PermissionDefinitionCacheItem>
{
    private static readonly JsonSerializerOptions Options = new()
    {
        ReferenceHandler = ReferenceHandler.Preserve
    };

    public void Serialize(PermissionDefinitionCacheItem value, IBufferWriter<byte> target)
    {
        using var writer = new Utf8JsonWriter(target);
        JsonSerializer.Serialize(writer, value, Options);
    }

    public PermissionDefinitionCacheItem Deserialize(ReadOnlySequence<byte> source)
    {
        var reader = new Utf8JsonReader(source);
        return JsonSerializer.Deserialize<PermissionDefinitionCacheItem>(ref reader, Options)!;
    }
}