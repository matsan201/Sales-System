using System;

namespace SalesSystem.Application.Users;

public record UserDto(Guid Id, string FullName, string Username, string RoleName, Guid RoleId, bool IsActive);
public record CreateUserRequest(string FullName, string Username, string Password, Guid RoleId);
public record UpdateUserRequest(Guid Id, string FullName, string Username, string? NewPassword, Guid RoleId);