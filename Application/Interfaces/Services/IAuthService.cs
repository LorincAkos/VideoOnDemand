using Application.DTOs.Auth;

namespace Application.Interfaces.Services
{
    public interface IAuthService
    {
        Task<AuthUserDto?> RegisterAsync(RegisterDto dto, CancellationToken ct);
        Task<AuthUserDto?> LoginAsync(LoginDto dto, CancellationToken ct);
        Task<AuthUserDto?> GetCurrentUserAsync(int userId, CancellationToken ct);
    }
}
