using Semana7Api.Application.DTOs;

namespace Semana7Api.Application.Interfaces;

public interface IAuthService
{
    Task<(bool Success, LoginResponse? Response, string? Error)> LoginAsync(LoginRequest request);
    Task LogoutAsync();
    Task<AuthStatusResponse> GetStatusAsync();
}
