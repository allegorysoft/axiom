using System;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Allegory.Axiom.Exceptions;

namespace Allegory.Axiom.Feature;

public class FeatureValueManager(IServiceProvider serviceProvider) : FeatureValueManagerBase(serviceProvider)
{
    public override async Task SetAsync<T>(
        FeatureDefinition definition,
        FeatureValueIdentifier identifier,
        T value,
        bool checkFallbackValue = true)
    {
        CheckContributorAllowedToSet(definition, identifier);

        var json = JsonSerializer.Serialize(value);
        var element = JsonElement.Parse(json);

        if (checkFallbackValue &&
            await RemoveIfFallbackValueEqualsAsync(definition, identifier, element))
        {
            return;
        }

        await FeatureValueStore.SetAsync(definition.Name, identifier, new FeatureValue(element));
    }

    protected virtual void CheckContributorAllowedToSet(
        FeatureDefinition definition,
        FeatureValueIdentifier identifier)
    {
        if (identifier.Name is DefaultFeatureValueContributor.ContributorName)
        {
            throw new BusinessException(FeatureExceptionCodes.ContributorDoesNotSupportUpdates)
                .AddData("ContributorName", identifier.Name);
        }
    }

    protected virtual async ValueTask<bool> RemoveIfFallbackValueEqualsAsync(
        FeatureDefinition definition,
        FeatureValueIdentifier identifier,
        JsonElement element)
    {
        foreach (var contributor in Contributors.SkipWhile(c => c.Name != identifier.Name).Skip(1))
        {
            var result = await contributor.FindAsync(definition, identifier);

            if (result is null)
            {
                continue;
            }

            if (JsonElement.DeepEquals(result.Value, element))
            {
                await FeatureValueStore.RemoveAsync(definition.Name, identifier);
                return true;
            }

            return false;
        }

        return false;
    }
}