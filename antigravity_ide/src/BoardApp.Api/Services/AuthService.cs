using BoardApp.Api.Data.Repositories;
using BoardApp.Shared.Common;
using BoardApp.Shared.Dtos;

namespace BoardApp.Api.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly ILogger<AuthService> _logger;

    public AuthService(IUserRepository userRepository, ILogger<AuthService> logger)
    {
        _userRepository = userRepository;
        _logger = logger;
    }

    public async Task<ApiResponse<LoginResponseDto>> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
        {
            return ApiResponse<LoginResponseDto>.Fail("아이디와 비밀번호를 모두 입력해주세요.");
        }

        var user = await _userRepository.GetByUsernameAsync(request.Username.Trim(), cancellationToken);
        if (user == null)
        {
            _logger.LogWarning("Login failed: user '{Username}' not found", request.Username);
            return ApiResponse<LoginResponseDto>.Fail("아이디 또는 비밀번호가 올바르지 않습니다.");
        }

        bool isValidPassword = false;

        // Try BCrypt verification first
        try
        {
            if (user.Password.StartsWith("$2a$") || user.Password.StartsWith("$2b$") || user.Password.StartsWith("$2y$"))
            {
                isValidPassword = BCrypt.Net.BCrypt.Verify(request.Password, user.Password);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error verifying BCrypt password hash for user {Username}", user.Username);
        }

        // Fallback to plain text match if BCrypt was not matched
        if (!isValidPassword && user.Password == request.Password)
        {
            isValidPassword = true;
        }

        if (!isValidPassword)
        {
            _logger.LogWarning("Login failed: password mismatch for user '{Username}'", request.Username);
            return ApiResponse<LoginResponseDto>.Fail("아이디 또는 비밀번호가 올바르지 않습니다.");
        }

        var responseDto = new LoginResponseDto
        {
            UserId = user.UserId,
            Username = user.Username,
            Email = user.Email,
            Role = user.Role,
            Token = Guid.NewGuid().ToString("N") // Simple session token for client session
        };

        _logger.LogInformation("User '{Username}' logged in successfully", user.Username);
        return ApiResponse<LoginResponseDto>.Ok(responseDto, "로그인에 성공했습니다.");
    }
}
