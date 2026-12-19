using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SalesSystem.Application.Interfaces;
using SalesSystem.Domain.Entities;

namespace SalesSystem.Application.Users;

public class UserService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;

    public UserService(IUserRepository userRepository, IPasswordHasher passwordHasher)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
    }

    public async Task<List<UserDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var users = await _userRepository.GetAllAsync(cancellationToken);
        return users.Select(u => new UserDto(
            u.Id, u.FullName, u.Username, u.Role.Name, u.RoleId, u.IsActive
        )).ToList();
    }

    public async Task<UserDto> CreateAsync(CreateUserRequest request, CancellationToken cancellationToken = default)
    {
        var normalizedUsername = request.Username.Trim().ToLowerInvariant();

        if (await _userRepository.UsernameExistsAsync(normalizedUsername, Guid.Empty, cancellationToken))
            throw new InvalidOperationException($"El usuario '{normalizedUsername}' ya existe.");

        var user = new User
        {
            FullName = request.FullName.Trim(),
            Username = normalizedUsername,
            PasswordHash = _passwordHasher.Hash(request.Password),
            RoleId = request.RoleId,
            IsActive = true
        };

        await _userRepository.AddAsync(user, cancellationToken);
        var created = await _userRepository.GetByIdAsync(user.Id, cancellationToken) ?? user;

        return new UserDto(created.Id, created.FullName, created.Username, created.Role?.Name ?? "", created.RoleId, created.IsActive);
    }

    public async Task UpdateAsync(UpdateUserRequest request, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new KeyNotFoundException("Usuario no encontrado.");

        var normalizedUsername = request.Username.Trim().ToLowerInvariant();
        if (await _userRepository.UsernameExistsAsync(normalizedUsername, user.Id, cancellationToken))
            throw new InvalidOperationException($"El usuario '{normalizedUsername}' ya está en uso.");

        user.FullName = request.FullName.Trim();
        user.Username = normalizedUsername;
        user.RoleId = request.RoleId;

        if (!string.IsNullOrWhiteSpace(request.NewPassword))
            user.PasswordHash = _passwordHasher.Hash(request.NewPassword);

        await _userRepository.UpdateAsync(user, cancellationToken);
    }

    public async Task SetActiveStatusAsync(Guid userId, bool isActive, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdAsync(userId, cancellationToken)
            ?? throw new KeyNotFoundException("Usuario no encontrado.");

        if (isActive) user.Activate();
        else user.Deactivate();

        await _userRepository.UpdateAsync(user, cancellationToken);
    }

    /// <summary>
    /// Si el usuario tiene ventas o cierres de caja, hace baja lógica (IsActive = false).
    /// </summary>
    public async Task DeleteOrDeactivateAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdAsync(userId, cancellationToken)
            ?? throw new KeyNotFoundException("Usuario no encontrado.");

        if (await _userRepository.HasOperationalHistoryAsync(userId, cancellationToken))
        {
            user.Deactivate();
            await _userRepository.UpdateAsync(user, cancellationToken);
        }
        else
        {
            await _userRepository.DeleteAsync(user, cancellationToken);
        }
    }
}