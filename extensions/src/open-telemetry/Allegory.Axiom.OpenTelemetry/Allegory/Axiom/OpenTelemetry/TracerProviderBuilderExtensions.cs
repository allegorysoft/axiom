using Allegory.Axiom.EventBus;
using Allegory.Axiom.Feature;
using Allegory.Axiom.Localization;
using Allegory.Axiom.Permission;
using Allegory.Axiom.Setting;
using Allegory.Axiom.UnitOfWork;
using OpenTelemetry.Trace;

namespace Allegory.Axiom.OpenTelemetry;

public static class TracerProviderBuilderExtensions
{
    extension(TracerProviderBuilder builder)
    {
        public TracerProviderBuilder AddAxiomInstrumentation()
        {
            return builder
                .AddEventBusInstrumentation()
                .AddFeatureInstrumentation()
                .AddLocalizationInstrumentation()
                .AddPermissionInstrumentation()
                .AddSettingInstrumentation()
                .AddUnitOfWorkInstrumentation();
        }

        public TracerProviderBuilder AddEventBusInstrumentation()
        {
            return builder.AddSource(EventBusActivity.Name);
        }

        public TracerProviderBuilder AddFeatureInstrumentation()
        {
            return builder.AddSource(FeatureActivity.Name);
        }

        public TracerProviderBuilder AddLocalizationInstrumentation()
        {
            return builder.AddSource(LocalizationActivity.Name);
        }

        public TracerProviderBuilder AddPermissionInstrumentation()
        {
            return builder.AddSource(PermissionActivity.Name);
        }

        public TracerProviderBuilder AddSettingInstrumentation()
        {
            return builder.AddSource(SettingActivity.Name);
        }

        public TracerProviderBuilder AddUnitOfWorkInstrumentation()
        {
            return builder.AddSource(UnitOfWorkActivity.Name);
        }
    }
}