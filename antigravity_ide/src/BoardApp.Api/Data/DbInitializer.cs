using BoardApp.Api.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace BoardApp.Api.Data;

public static class DbInitializer
{
    /// <summary>
    /// 기본 사용자 계정을 시딩한다.
    /// 계정 정보는 설정(Seed:Username, Seed:Password, Seed:Email)에서 읽으며,
    /// 비밀번호는 소스에 두지 않고 appsettings.Local.json 또는 환경변수(Seed__Password)로 주입한다.
    /// </summary>
    public static async Task InitializeAsync(BoardDbContext context, IConfiguration configuration, ILogger logger)
    {
        var username = configuration["Seed:Username"];
        var password = configuration["Seed:Password"];

        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            logger.LogInformation("Seed:Username / Seed:Password not configured. Skipping default user seeding.");
            return;
        }

        var email = configuration["Seed:Email"];
        if (string.IsNullOrWhiteSpace(email))
        {
            email = $"{username}@example.com";
        }

        try
        {
            var existingUser = await context.Users.FirstOrDefaultAsync(u => u.Username == username);
            if (existingUser == null)
            {
                logger.LogInformation("Creating default user '{Username}' in TB_USER...", username);
                var newUser = new User
                {
                    Username = username,
                    Password = BCrypt.Net.BCrypt.HashPassword(password),
                    Email = email,
                    Role = "ROLE_USER",
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                };

                await context.Users.AddAsync(newUser);
                await context.SaveChangesAsync();
                logger.LogInformation("Default user '{Username}' registered with ID: {UserId}", username, newUser.UserId);
            }
            else
            {
                logger.LogInformation("Default user '{Username}' already exists (ID: {UserId})", username, existingUser.UserId);
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred during database initialization / seeding");
            throw;
        }
    }
}
