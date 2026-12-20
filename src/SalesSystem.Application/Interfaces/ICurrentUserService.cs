using System;
using System.Collections.Generic;

namespace SalesSystem.Application.Interfaces;

public interface ICurrentUserService
{
    Guid UserId { get; }
    string? FullName { get; }
    string? UserName { get; }
    string? RoleName { get; }
    IReadOnlyCollection<string> Permissions { get; }
    bool IsAuthenticated { get; }
    
    void SetUser(Guid userId, string fullName, string username, string roleName, IEnumerable<string> permissions);
    void Clear();
    bool HasPermission(string permissionCode);
}