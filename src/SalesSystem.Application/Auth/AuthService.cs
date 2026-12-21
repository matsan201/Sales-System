using System.Threading;
using System.Threading.Tasks;
using SalesSystem.Application.Interfaces;

namespace SalesSystem.Application.Auth;

public class AuthService
{
    private const string GenericErrorMessage = "Invalid credentials or inactive account.";

    private readonly IUserRepository _userRepository;
    private readonly IRoleRepository _roleRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ICurrentUserService _currentUserService;

    public AuthService(
        IUserRepository userRepository,
        IRoleRepository roleRepository,
        IPasswordHasher passwordHasher,
        ICurrentUserService currentUserService)
    {
        _userRepository = userRepository;
        _roleRepository = roleRepository;
        _passwordHasher = passwordHasher;
        _currentUserService = currentUserService;
    }

    public async Task<LoginResult> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
            return LoginResult.Failure(GenericErrorMessage);

        var normalizedUsername = request.Username.Trim().ToLowerInvariant();
        var user = await _userRepository.GetByUsernameAsync(normalizedUsername, ct);

        if (user is null || !user.IsActive)
            return LoginResult.Failure(GenericErrorMessage);

        var passwordValid = _passwordHasher.Verify(request.Password, user.PasswordHash);
        if (!passwordValid)
            return LoginResult.Failure(GenericErrorMessage);

        var permissions = await _roleRepository.GetPermissionCodesByUserIdAsync(user.Id, ct);

        _currentUserService.SetUser(user.Id, user.FullName, user.Username, user.Role.Name, permissions);

        var dto = new AuthenticatedUserDto(user.Id, user.FullName, user.Username, user.Role.Name, permissions);
        return LoginResult.Success(dto);
    }

    public void Logout()
    {
        _currentUserService.Clear();
    }
}