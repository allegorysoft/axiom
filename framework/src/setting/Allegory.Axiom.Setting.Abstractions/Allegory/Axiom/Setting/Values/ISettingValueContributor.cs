using System.Collections.Generic;
using System.Collections.Immutable;
using System.Threading.Tasks;

namespace Allegory.Axiom.Setting;

public interface ISettingValueContributor
{
    const string Configuration = "C";
    const string Global = "G";
    const string Tenant = "T";
    const string User = "U";

    string Name { get; }

    bool IsEncrypted => true;

    ValueTask<SettingValue?> FindAsync(SettingDefinition definition);

    ValueTask<ImmutableDictionary<string, SettingValue>> FindAsync(
        IReadOnlyCollection<SettingDefinition> definitions);

    ValueTask<SettingValue?> FindAsync(
        SettingDefinition definition,
        SettingValueIdentifier identifier);

    ValueTask<ImmutableDictionary<string, SettingValue>> FindAsync(
        IReadOnlyCollection<SettingDefinition> definitions,
        SettingValueIdentifier identifier);
}