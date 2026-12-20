using System;
using System.Collections.Generic;
using SalesSystem.Domain.Enums;

namespace SalesSystem.Application.Roles;

public record PermissionDto(Guid Id, string Code, string Name, string Description, PermissionType Type);

public record RolePermissionMatrixDto(
    Guid RoleId,
    string RoleName,
    string Description,
    List<PermissionDto> Permissions);

public record UpdateRolePermissionsRequest(
    Guid RoleId,
    Guid CurrentUserId,
    List<Guid> PermissionIds);