using backend.Dtos;

namespace backend.Services;

public interface IAuthService
{
    Task<LoginResponseDto?> AuthenticateAsync(LoginRequestDto request, CancellationToken ct = default);
    Task<UserDto?> GetUserByIdAsync(int userId, CancellationToken ct = default);
    Task<List<UserDto>> GetEngineersAsync(CancellationToken ct = default);
}
