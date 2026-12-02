using Board.Core;
using Board.Data;
using Microsoft.EntityFrameworkCore;

namespace Board.Api;

public static class SeedUser
{
    public static async Task RunAsync(IServiceProvider services, IConfiguration config)
    {
        var username = config["Seed:Username"] ?? throw new InvalidOperationException("Seed:Username 설정이 필요합니다.");
        var password = config["Seed:Password"] ?? throw new InvalidOperationException("Seed:Password 설정이 필요합니다.");
        var db = services.GetRequiredService<BoardDbContext>();
        var passwords = services.GetRequiredService<PasswordService>();
        var user = await db.Users.SingleOrDefaultAsync(x => x.Username == username);
        if (user is not null)
        {
            if (!passwords.Verify(password, user.Password))
                throw new InvalidOperationException("기존 계정의 비밀번호가 다릅니다. 기존 계정을 자동 변경하지 않습니다.");
            Console.WriteLine("기존 계정 확인 완료: 비밀번호가 일치합니다. 데이터 변경 없음.");
            return;
        }
        db.Users.Add(new BoardUser { Username = username, Password = passwords.Hash(password),
            Email = $"{username}@example.com", Role = "ROLE_USER", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow });
        await db.SaveChangesAsync();
        Console.WriteLine("튜토리얼 계정을 신규 등록했습니다.");
    }
}
