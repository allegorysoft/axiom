using System;

namespace Allegory.Axiom.Permission;

public interface IPermissionGrantStore
{
    
}

public readonly record struct PermissionGrantIdentifier(string Name, string? Key, Guid Tenant);