using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SalesSystem.Domain.Entities;

namespace SalesSystem.Application.Interfaces;

public interface IRoleRepository
{
    Task<List<Role>> GetAllWithPermissionsAsync(CancellationToken ct = default);
    Task<Role?> GetByIdWithPermissionsAsync(Guid roleId, CancellationToken ct = default);
    Task<List<Permission>> GetAllPermissionsAsync(CancellationToken ct = default);
    Task<List<string>> GetPermissionCodesByUserIdAsync(Guid userId, CancellationToken ct = default);
    Task ReplaceRolePermissionsAsync(Guid roleId, IEnumerable<Guid> permissionIds, CancellationToken ct = default);
}