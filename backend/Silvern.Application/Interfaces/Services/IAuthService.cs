using Silvern.Application.DTOs.Request.Auth;
using Silvern.Application.DTOs.Response.Auth;

namespace Silvern.Application.Interfaces.Services;

public interface IAuthService
{
    Task<UserResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default);

    Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);

    Task<UserResponse> GetCurrentUserAsync(CancellationToken cancellationToken = default);
}
