using System;
using Allegory.Axiom.Domain.Repositories;

namespace Allegory.Axiom.Permission;

public interface IPermissionDefinitionRecordRepository : IRepository<PermissionDefinitionRecord, Guid>;