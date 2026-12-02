using BoardApp.Shared.Dtos;

namespace BoardApp.Client.Services;

public interface IAuthContext
{
    UserDto? CurrentUser { get; }
    string? Token { get; }
    bool IsAuthenticated { get; }

    void SetUser(LoginResponseDto loginResponse);
    void Clear();
}

public class AuthContext : IAuthContext
{
    public UserDto? CurrentUser { get; private set; }
    public string? Token { get; private set; }
    public bool IsAuthenticated => CurrentUser != null;

    public void SetUser(LoginResponseDto loginResponse)
    {
        CurrentUser = new UserDto
        {
            UserId = loginResponse.UserId,
            Username = loginResponse.Username,
            Email = loginResponse.Email,
            Role = loginResponse.Role
        };
        Token = loginResponse.Token;
    }

    public void Clear()
    {
        CurrentUser = null;
        Token = null;
    }
}

