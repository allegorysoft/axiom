using System;

namespace Allegory.Axiom.Permission.Grants;

public interface IPermissionGrantStore
{
    
}

public readonly record struct PermissionGrantIdentifier(string Name, string? Key, Guid Tenant);