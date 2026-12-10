using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Allegory.Axiom.AspNetCore;
using Allegory.Axiom.DependencyInjection;
using Microsoft.AspNetCore.Http.Metadata;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

public class ParentTagTransformer : IOpenApiDocumentTransformer, ISingletonService
{
    protected ConcurrentDictionary<string, DocumentTags?> Tags { get; } = [];

    public virtual Task TransformAsync(
        OpenApiDocument document,
        OpenApiDocumentTransformerContext context,
        CancellationToken cancellationToken)
    {
        var tags = Tags.GetOrAdd(
            context.DocumentName,
            static (_, state) => state.instance.GetDocumentInfo(state.document, state.context, state.cancellationToken),
            (instance: this, document, context, cancellationToken));

        if (tags == null)
        {
            return Task.CompletedTask;
        }

        document.Tags ??= new HashSet<OpenApiTag>();

        foreach (var parentTag in tags.Parents)
        {
            if (document.Tags.Any(d => d.Name == parentTag.Name))
            {
                continue;
            }

            document.Tags.Add(parentTag);
        }

        foreach (var tag in document.Tags)
        {
            if (tag.Name is not null && tags.Map.TryGetValue(tag.Name, out var parentTag))
            {
                tag.Parent = new OpenApiTagReference(parentTag.Name, document);
                tag.Kind ??= "nav";
            }
        }

        return Task.CompletedTask;
    }

    protected virtual DocumentTags? GetDocumentInfo(
        OpenApiDocument document,
        OpenApiDocumentTransformerContext context,
        CancellationToken cancellationToken)
    {
        var parentTagMap = GetParentTagMap(context);

        if (parentTagMap.Count == 0)
        {
            return null;
        }

        var parentTags = parentTagMap.Values
            .DistinctBy(static m => m.Name)
            .Select(m => new OpenApiTag
            {
                Name = m.Name,
                Summary = m.Summary,
                Kind = "nav"
            })
            .ToHashSet();

        return new DocumentTags(parentTagMap, parentTags);
    }

    protected virtual Dictionary<string, ParentTag> GetParentTagMap(
        OpenApiDocumentTransformerContext context)
    {
        var maps = new Dictionary<string, ParentTag>();

        foreach (var description in context.DescriptionGroups.SelectMany(g => g.Items))
        {
            var parentTag = description.ActionDescriptor.EndpointMetadata
                .OfType<ParentTagAttribute>()
                .FirstOrDefault();

            if (parentTag == null)
            {
                continue;
            }

            var tags = description.ActionDescriptor.EndpointMetadata
                .OfType<ITagsMetadata>()
                .SelectMany(x => x.Tags)
                .ToHashSet();

            if (tags.Count == 0 &&
                description.ActionDescriptor is ControllerActionDescriptor controller)
            {
                tags.Add(controller.ControllerName);
            }

            foreach (var tag in tags)
            {
                maps.TryAdd(tag, new ParentTag(parentTag.Name, parentTag.Summary));
            }
        }

        return maps;
    }

    protected sealed record DocumentTags(
        Dictionary<string, ParentTag> Map,
        HashSet<OpenApiTag> Parents);

    protected sealed record ParentTag(string Name, string Summary);
}