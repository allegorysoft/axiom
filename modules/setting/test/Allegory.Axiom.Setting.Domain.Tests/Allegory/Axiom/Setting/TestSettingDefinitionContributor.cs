using Allegory.Axiom.DependencyInjection;

namespace Allegory.Axiom.Setting;

public class TestSettingDefinitionContributor : ISettingDefinitionContributor, ISingletonService
{
    public const string Setting1 = "Setting1";
    public const string Setting2 = "Setting2";
    public const string Setting3 = "Setting3";

    public void Contribute(SettingDefinitionContext context)
    {
        context.Add(new SettingDefinition(Setting1, isPublic: true));
        context.Add(new SettingDefinition(Setting2));
        context.Add(new SettingDefinition(Setting3));
    }
}