using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http.Metadata;

namespace Allegory.Axiom.AspNetCore;

/// <summary>
/// Specifies OpenAPI tags for a controller or endpoint that are inherited by derived controllers.
/// </summary>
/// <remarks>
/// Unlike the built-in <see cref="Microsoft.AspNetCore.Http.TagsAttribute"/>, this attribute sets
/// <see cref="AttributeUsageAttribute.Inherited"/> to <see langword="true"/> and
/// <see cref="AttributeUsageAttribute.AllowMultiple"/> to <see langword="true"/>, allowing derived controllers
/// and actions to inherit and append tags from base controllers.
/// </remarks>
/// <param name="tags">The collection of OpenAPI tag names to associate with the endpoint.</param>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class InheritableTagsAttribute(params string[] tags) : Attribute, ITagsMetadata
{
    public IReadOnlyList<string> Tags { get; } = tags;
}
