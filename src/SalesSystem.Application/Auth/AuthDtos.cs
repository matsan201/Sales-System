using System;
using System.Collections.Generic;

namespace SalesSystem.Application.Auth;

public record LoginRequest(string Username, string Password);

public record AuthenticatedUserDto(
    Guid Id,
    string FullName,
    string Username,
    string RoleName,
    IReadOnlyCollection<string> Permissions);

public record LoginResult(
    bool Succeeded,
    string? ErrorMessage = null,
    AuthenticatedUserDto? User = null)
{
    public static LoginResult Success(AuthenticatedUserDto user) => new(true, null, user);
    public static LoginResult Failure(string errorMessage) => new(false, errorMessage, null);
}