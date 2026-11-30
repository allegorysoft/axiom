using System.Collections.Generic;
using System.Collections.Immutable;
using System.Threading.Tasks;

namespace Allegory.Axiom.Setting;

public interface ISettingValueStore
{
    ValueTask<SettingValue?> FindAsync(string name, SettingValueIdentifier identifier);

    ValueTask<ImmutableDictionary<string, SettingValue>> FindAsync(
        IEnumerable<string> names,
        SettingValueIdentifier identifier);

    Task SetAsync(string name, SettingValueIdentifier identifier, SettingValue value);

    Task RemoveAsync(string name, SettingValueIdentifier identifier);
}