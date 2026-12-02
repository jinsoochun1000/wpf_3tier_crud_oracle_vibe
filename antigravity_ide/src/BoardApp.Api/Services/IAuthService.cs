using BoardApp.Shared.Common;
using BoardApp.Shared.Dtos;

namespace BoardApp.Api.Services;

public interface IAuthService
{
    Task<ApiResponse<LoginResponseDto>> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken = default);
}
