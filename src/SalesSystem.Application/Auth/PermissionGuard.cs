using SalesSystem.Application.Exceptions;
using SalesSystem.Application.Interfaces;

namespace SalesSystem.Application.Auth;

public class PermissionGuard
{
    private readonly ICurrentUserService _currentUser;

    public PermissionGuard(ICurrentUserService currentUser)
    {
        _currentUser = currentUser;
    }

    public void EnsurePermission(string permissionCode)
    {
        if (!_currentUser.IsAuthenticated || !_currentUser.HasPermission(permissionCode))
        {
            throw new  ForbiddenAccessException(permissionCode);
        }
    }
}