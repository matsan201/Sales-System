using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SalesSystem.Application.Interfaces;
using SalesSystem.Domain.Entities;

namespace SalesSystem.Infrastructure.Persistence.Repositories;

public class RoleRepository : IRoleRepository
{
    private readonly AppDbContext _context;
    
    public RoleRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<List<Role>> GetAllWithPermissionsAsync(CancellationToken ct = default) =>
        _context.Roles
            .Include(r => r.RolePermissions)
            .ThenInclude(rp => rp.Permission)
            .OrderBy(r => r.Name)
            .ToListAsync(ct);
    
    public Task<Role?> GetByIdWithPermissionsAsync(Guid roleId, CancellationToken ct = default) =>
        _context.Roles
            .Include(r => r.RolePermissions)
            .ThenInclude(rp => rp.Permission)
            .FirstOrDefaultAsync(r => r.Id == roleId, ct);

    public Task<List<Permission>> GetAllPermissionsAsync(CancellationToken ct = default) =>
        _context.Permissions
            .OrderBy(p => p.Type)
            .ThenBy(p => p.Name)
            .ToListAsync(ct);

    public async Task<List<string>> GetPermissionCodesByUserIdAsync(Guid userId, CancellationToken ct = default)
    {
        return await _context.Users
            .Where(u => u.Id == userId && u.IsActive)
            .SelectMany(u => u.Role.RolePermissions)
            .Select(rp => rp.Permission.Code)
            .ToListAsync(ct);
    }

    public async Task ReplaceRolePermissionsAsync(Guid roleId, IEnumerable<Guid> permissionIds, CancellationToken ct = default)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync(ct);

        var existing = await _context.RolePermissions
            .Where(rp => rp.RoleId == roleId)
            .ToListAsync(ct);

        _context.RolePermissions.RemoveRange(existing);

        var newAssignments = permissionIds
            .Distinct()
            .Select(pid => new RolePermission { RoleId = roleId, PermissionId = pid });

        await _context.RolePermissions.AddRangeAsync(newAssignments, ct);
        await _context.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
    }
}
