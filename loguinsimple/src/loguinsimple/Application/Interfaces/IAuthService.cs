using loguinsimple.Application.Dtos;

namespace loguinsimple.Application.Interfaces;

public interface IAuthService
{
    Task<LoginResponse?> LoginAsync(LoginRequest request, CancellationToken ct = default);
}