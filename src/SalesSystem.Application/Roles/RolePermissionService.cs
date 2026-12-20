using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SalesSystem.Application.Interfaces;
using SalesSystem.Domain.Constants;

namespace SalesSystem.Application.Roles;

public class RolePermissionService
{
    private readonly IRoleRepository _roleRepository;
    private readonly IUserRepository _userRepository;

    public RolePermissionService(IRoleRepository roleRepository, IUserRepository userRepository)
    {
        _roleRepository = roleRepository;
        _userRepository = userRepository;
    }

    public async Task<List<RolePermissionMatrixDto>> GetMatrixAsync(CancellationToken cancellationToken = default)
    {
        var roles = await _roleRepository.GetAllWithPermissionsAsync(cancellationToken);
        
        return roles.Select(r => new RolePermissionMatrixDto(
            r.Id,
            r.Name,
            r.Description,
            r.RolePermissions
                .Select(rp => new PermissionDto(
                    rp.Permission.Id,
                    rp.Permission.Code,
                    rp.Permission.Name,
                    rp.Permission.Description,
                    rp.Permission.Type))
                .OrderBy(p => p.Type)
                .ThenBy(p => p.Name)
                .ToList()
            )).ToList();
    }
    
    public async Task<List<PermissionDto>> GetAllPermissionsAsync(CancellationToken ct = default)
    {
        var permissions = await _roleRepository.GetAllPermissionsAsync(ct);
        return permissions
            .Select(p => new PermissionDto(p.Id, p.Code, p.Name, p.Description, p.Type))
            .OrderBy(p => p.Type)
            .ThenBy(p => p.Name)
            .ToList();
    }
    
    /// <summary>
    /// Permite actualizar la matriz de permisos de un rol.
    /// Impide que el administrador se quite a sí mismo el acceso al módulo de seguridad/usuarios.
    /// </summary>
    public async Task UpdateRolePermissionsAsync(UpdateRolePermissionsRequest request, CancellationToken ct = default)
    {
        var role = await _roleRepository.GetByIdWithPermissionsAsync(request.RoleId, ct)
            ?? throw new KeyNotFoundException("Rol no encontrado.");

        var currentUser = await _userRepository.GetByIdAsync(request.CurrentUserId, ct)
            ?? throw new KeyNotFoundException("Usuario actual no encontrado.");

        var allPermissions = await _roleRepository.GetAllPermissionsAsync(ct);
        var validPermissionIds = allPermissions.Select(p => p.Id).ToHashSet();

        var distinctRequestedIds = request.PermissionIds.Distinct().ToList();
        if (distinctRequestedIds.Any(id => !validPermissionIds.Contains(id)))
            throw new InvalidOperationException("Uno o más permisos enviados no son válidos.");

        if (currentUser.RoleId == role.Id)
        {
            var securityPermissionIds = allPermissions
                .Where(p => p.Code == PermissionCodes.MenuSecurity || p.Code == PermissionCodes.MenuUsers)
                .Select(p => p.Id)
                .ToList();

            var missingSecurity = securityPermissionIds.Any(id => !distinctRequestedIds.Contains(id));
            if (missingSecurity)
                throw new InvalidOperationException("No puedes quitarte a ti mismo el acceso al módulo de Usuarios o Seguridad.");
        }

        await _roleRepository.ReplaceRolePermissionsAsync(role.Id, distinctRequestedIds, ct);
    }

    /// <summary>
    /// Devuelve los códigos de permiso actuales desde BD (para re-login o refresco de sesión).
    /// </summary>
    public Task<List<string>> RefreshUserPermissionsAsync(Guid userId, CancellationToken ct = default)
        => _roleRepository.GetPermissionCodesByUserIdAsync(userId, ct);
}