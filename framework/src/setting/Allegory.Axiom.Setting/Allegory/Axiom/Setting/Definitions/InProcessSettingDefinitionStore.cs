using System.Collections.Immutable;
using System.Threading.Tasks;
using Allegory.Axiom.DependencyInjection;

namespace Allegory.Axiom.Setting;

[Dependency(Strategy = RegistrationStrategy.TryAdd)]
public class InProcessSettingDefinitionStore(
    ISettingDefinitionProvider provider) :
    ISettingDefinitionStore, ISingletonService
{
    protected ISettingDefinitionProvider Provider { get; } = provider;

    public virtual ValueTask<ImmutableArray<SettingDefinition>> GetListAsync()
    {
        return ValueTask.FromResult(Provider.Definitions.Values);
    }

    public virtual ValueTask<SettingDefinition?> FindAsync(string name)
    {
        Provider.Definitions.TryGetValue(name, out var value);
        return ValueTask.FromResult(value);
    }
}