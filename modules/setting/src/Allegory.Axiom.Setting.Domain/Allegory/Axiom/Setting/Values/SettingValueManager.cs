using System;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Allegory.Axiom.Exceptions;

namespace Allegory.Axiom.Setting;

public class SettingValueManager(IServiceProvider serviceProvider) : SettingValueManagerBase(serviceProvider)
{
    public override async Task SetAsync<T>(
        SettingDefinition definition,
        SettingValueIdentifier identifier,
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

        if (definition.IsEncrypted && Contributors.Single(c => c.Name == identifier.Name).IsEncrypted)
        {
            element = JsonSerializer.SerializeToElement(StringEncryptionService.Encrypt(json));
        }

        await SettingValueStore.SetAsync(definition.Name, identifier, new SettingValue(element));
    }

    protected virtual void CheckContributorAllowedToSet(
        SettingDefinition definition,
        SettingValueIdentifier identifier)
    {
        if (!IsContributorAllowed(definition, identifier.Name))
        {
            throw new BusinessException(SettingExceptionCodes.ContributorNotAllowed)
                .AddData("SettingName", definition.Name)
                .AddData("ContributorName", identifier.Name);
        }

        if (identifier.Name is
            DefaultSettingValueContributor.ContributorName or
            ISettingValueContributor.Configuration)
        {
            throw new BusinessException(SettingExceptionCodes.ContributorDoesNotSupportUpdates)
                .AddData("ContributorName", identifier.Name);
        }
    }

    protected virtual async ValueTask<bool> RemoveIfFallbackValueEqualsAsync(
        SettingDefinition definition,
        SettingValueIdentifier identifier,
        JsonElement element)
    {
        foreach (var contributor in Contributors.SkipWhile(c => c.Name != identifier.Name).Skip(1))
        {
            if (!IsContributorAllowed(definition, contributor.Name))
            {
                continue;
            }

            var result = await contributor.FindAsync(definition, identifier);

            if (result is null)
            {
                continue;
            }

            if (IsSettingValueEquals(definition, contributor, result, element))
            {
                await SettingValueStore.RemoveAsync(definition.Name, identifier);
                return true;
            }

            return false;
        }

        return false;
    }

    protected virtual bool IsSettingValueEquals(
        SettingDefinition definition,
        ISettingValueContributor contributor,
        SettingValue value,
        JsonElement element)
    {
        var compareValue = value.Value;

        if (definition.IsEncrypted && contributor.IsEncrypted)
        {
            compareValue = DecryptSettingValue(value);
        }

        return JsonElement.DeepEquals(element, compareValue);
    }
}