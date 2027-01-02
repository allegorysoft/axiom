using System.Threading.Tasks;
using Allegory.Axiom.Exceptions;

namespace Allegory.Axiom.Permission;

public static class PermissionAbstractionsExtensions
{
    extension(IPermissionDefinitionStore store)
    {
        public async ValueTask<PermissionGroupDefinition> GetGroupAsync(string name)
        {
            var group = await store.FindGroupAsync(name);

            if (group == null)
            {
                throw new NotFoundException(PermissionExceptionCodes.GroupDefinitionNotFound)
                    .AddData("name", name);
            }

            return group;
        }

        public async ValueTask<PermissionDefinition> GetPermissionAsync(string name)
        {
            var definition = await store.FindPermissionAsync(name);

            if (definition == null)
            {
                throw new NotFoundException(PermissionExceptionCodes.DefinitionNotFound)
                    .AddData("name", name);
            }

            return definition;
        }
    }
}