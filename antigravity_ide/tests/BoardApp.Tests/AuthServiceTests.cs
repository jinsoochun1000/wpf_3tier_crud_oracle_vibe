using BoardApp.Api.Data.Entities;
using BoardApp.Api.Data.Repositories;
using BoardApp.Api.Services;
using BoardApp.Shared.Dtos;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace BoardApp.Tests;

public class MockUserRepository : IUserRepository
{
    private readonly List<User> _users = new();

    public MockUserRepository(List<User> initialUsers)
    {
        _users.AddRange(initialUsers);
    }

    public Task<User?> GetByIdAsync(long userId, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_users.FirstOrDefault(u => u.UserId == userId));
    }

    public Task<User?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_users.FirstOrDefault(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase)));
    }

    public Task<bool> ExistsByUsernameAsync(string username, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_users.Any(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase)));
    }

    public Task<User> AddAsync(User user, CancellationToken cancellationToken = default)
    {
        user.UserId = _users.Count + 1;
        _users.Add(user);
        return Task.FromResult(user);
    }
}

public class AuthServiceTests
{
    [Fact]
    public async Task LoginAsync_WithValidCredentials_ReturnsSuccess()
    {
        // Arrange
        var hashedPassword = BCrypt.Net.BCrypt.HashPassword("test-password");
        var users = new List<User>
        {
            new()
            {
                UserId = 1,
                Username = "stk6",
                Password = hashedPassword,
                Email = "stk6@example.com",
                Role = "ROLE_USER"
            }
        };

        var userRepo = new MockUserRepository(users);
        var authService = new AuthService(userRepo, NullLogger<AuthService>.Instance);

        var request = new LoginRequestDto
        {
            Username = "stk6",
            Password = "test-password"
        };

        // Act
        var result = await authService.LoginAsync(request);

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.Equal("stk6", result.Data.Username);
        Assert.Equal(1, result.Data.UserId);
        Assert.Equal("ROLE_USER", result.Data.Role);
    }

    [Fact]
    public async Task LoginAsync_WithWrongPassword_ReturnsFail()
    {
        // Arrange
        var hashedPassword = BCrypt.Net.BCrypt.HashPassword("test-password");
        var users = new List<User>
        {
            new() { UserId = 1, Username = "stk6", Password = hashedPassword, Email = "stk6@test.com" }
        };

        var userRepo = new MockUserRepository(users);
        var authService = new AuthService(userRepo, NullLogger<AuthService>.Instance);

        var request = new LoginRequestDto
        {
            Username = "stk6",
            Password = "wrong_password"
        };

        // Act
        var result = await authService.LoginAsync(request);

        // Assert
        Assert.False(result.Success);
        Assert.Null(result.Data);
    }

    [Fact]
    public async Task LoginAsync_WithNonExistentUser_ReturnsFail()
    {
        // Arrange
        var userRepo = new MockUserRepository(new List<User>());
        var authService = new AuthService(userRepo, NullLogger<AuthService>.Instance);

        var request = new LoginRequestDto
        {
            Username = "unknown_user",
            Password = "password"
        };

        // Act
        var result = await authService.LoginAsync(request);

        // Assert
        Assert.False(result.Success);
    }
}
