using System;
using System.Text.Json;
using Allegory.Axiom.DependencyInjection;
using Allegory.Axiom.Setting;

namespace DefaultNamespace;

public class WebApp1SettingDefinitionContributor : ISettingDefinitionContributor, ISingletonService
{
    public void Contribute(SettingDefinitionContext context)
    {
        context.Add(new SettingDefinition("WebApp1-Private", new SettingValue(JsonElement.Parse("1"))));

        context.Add(SettingDefinition.Create("WebApp1-Bool", true, isPublic: true));
        context.Add(SettingDefinition.Create("WebApp1-String", "string-value", isPublic: true));
        context.Add(SettingDefinition.Create("WebApp1-Datetime", DateTime.MinValue, isPublic: true));
        context.Add(SettingDefinition.Create("WebApp1-Complex", new WebApp1ComplexSetting
        {
            Host = "127.0.0.1",
            Port = 1234
        }, isPublic: true, contributors: ["A", "B"]));
    }

    public void PostContribute(SettingDefinitionContext context)
    {
        if (context.Definitions.TryGetValue("WebApp1-Private", out var privateSetting))
        {
            context.Definitions["WebApp1-Private"] = privateSetting.Clone(isPublic: true);
        }
    }
}

public class WebApp1ComplexSetting
{
    public string Host { get; set; } = null!;
    public int Port { get; set; }
}