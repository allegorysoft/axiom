using System.Threading.Tasks;
using Allegory.Axiom.Exceptions;

namespace Allegory.Axiom.Feature;

public static class FeatureAbstractionsExtensions
{
    extension(IFeatureDefinitionStore store)
    {
        public async ValueTask<FeatureDefinition> GetAsync(string name)
        {
            var definition = await store.FindAsync(name);

            if (definition == null)
            {
                throw new NotFoundException(FeatureExceptionCodes.DefinitionNotFound)
                    .AddData("name", name);
            }

            return definition;
        }
    }

    extension(IFeatureValueManager manager)
    {
        public async ValueTask<T?> FindAsync<T>(string name)
        {
            var result = await manager.FindAsync(name);
            return result is null ? default : result.Get<T>();
        }

        public async ValueTask<T?> FindAsync<T>(FeatureDefinition definition)
        {
            var result = await manager.FindAsync(definition);
            return result is null ? default : result.Get<T>();
        }

        public async ValueTask<T> GetAsync<T>(string name)
        {
            var value = await manager.FindAsync<T>(name);

            if (value == null)
            {
                throw new NotFoundException(FeatureExceptionCodes.ValueNotFound)
                    .AddData("name", name);
            }

            return value;
        }

        public async ValueTask<FeatureValue> GetAsync(string name)
        {
            var value = await manager.FindAsync(name);

            if (value == null)
            {
                throw new NotFoundException(FeatureExceptionCodes.ValueNotFound)
                    .AddData("name", name);
            }

            return value;
        }
    }
}