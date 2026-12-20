using System;
using System.Collections.Generic;
using System.Linq;
using SalesSystem.Application.Interfaces;

namespace SalesSystem.Infrastructure.Security;

public class CurrentUserService : ICurrentUserService
{
    private HashSet<string> _permissions = new(StringComparer.OrdinalIgnoreCase);

    public Guid? UserId { get; private set; }
    public string? FullName { get; private set; }
    public string? Username { get; private set; }
    public string? RoleName { get; private set; }
    public IReadOnlyCollection<string> Permissions => _permissions;
    public bool IsAuthenticated => UserId.HasValue;

    public void SetUser(Guid userId, string fullName, string username, string roleName, IEnumerable<string> permissions)
    {
        UserId = userId;
        FullName = fullName;
        Username = username;
        RoleName = roleName;
        _permissions = permissions.ToHashSet(StringComparer.OrdinalIgnoreCase);
    }

    public void Clear()
    {
        UserId = null;
        FullName = null;
        Username = null;
        RoleName = null;
        _permissions.Clear();
    }

    public bool HasPermission(string permissionCode)
        => IsAuthenticated && _permissions.Contains(permissionCode);
}