using System.Text;
using Board.Contracts;
using FluentValidation;

namespace Board.Core;

public interface IBoardRepository
{
    Task<BoardUser?> FindUserAsync(string username, CancellationToken ct);
    Task<IReadOnlyList<PostSummary>> ListAsync(CancellationToken ct);
    Task<Post?> FindPostAsync(long id, CancellationToken ct);
    Task AddPostAsync(Post post, CancellationToken ct);
    void RemovePost(Post post);
    Task SaveAsync(CancellationToken ct);
}

public sealed class CreatePostValidator : AbstractValidator<CreatePostRequest>
{
    public CreatePostValidator()
    {
        RuleFor(x => x.Title).NotEmpty().WithMessage("제목을 입력하세요.")
            .Must(x => x is not null && Encoding.UTF8.GetByteCount(x.Trim()) <= 200)
            .WithMessage("제목은 UTF-8 기준 200바이트 이하여야 합니다.");
        RuleFor(x => x.Content).NotEmpty().WithMessage("내용을 입력하세요.")
            .MaximumLength(100_000).WithMessage("내용은 100,000자 이하여야 합니다.");
    }
}

public sealed class PasswordService
{
    // 기존 TB_USER의 BCrypt 해시와 호환. 신규 계정도 단방향 해시로 저장한다.
    public string Hash(string password) => BCrypt.Net.BCrypt.HashPassword(password, 12);
    public bool Verify(string password, string hash)
    {
        try { return BCrypt.Net.BCrypt.Verify(password, hash); }
        catch (Exception e) when (e is ArgumentException or BCrypt.Net.SaltParseException) { return false; }
    }
}

public sealed class AuthService(IBoardRepository repository, PasswordService passwords)
{
    private static readonly string DummyHash = BCrypt.Net.BCrypt.HashPassword("dummy-account-password", 12);
    public async Task<UserResponse> LoginAsync(LoginRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrEmpty(request.Password) ||
            request.Username.Length > 50 || Encoding.UTF8.GetByteCount(request.Password) > 72)
            throw new DomainException(401, "아이디 또는 비밀번호가 올바르지 않습니다.");
        var user = await repository.FindUserAsync(request.Username.Trim(), ct);
        var valid = passwords.Verify(request.Password, user?.Password ?? DummyHash);
        if (user is null || !valid) throw new DomainException(401, "아이디 또는 비밀번호가 올바르지 않습니다.");
        return new UserResponse(user.Id, user.Username);
    }
}

public sealed class PostService(IBoardRepository repository, IValidator<CreatePostRequest> validator)
{
    public Task<IReadOnlyList<PostSummary>> ListAsync(CancellationToken ct) => repository.ListAsync(ct);
    private async Task<Post> FindAsync(long id, CancellationToken ct) =>
        await repository.FindPostAsync(id, ct) ?? throw new DomainException(404, "게시글을 찾을 수 없습니다.");
    private static PostDetail Map(Post p) => new(p.Id, p.Title, p.Content, p.User.Username, p.UserId, p.CreatedAt, p.UpdatedAt);
    public async Task<PostDetail> GetAsync(long id, CancellationToken ct) => Map(await FindAsync(id, ct));
    public async Task<PostDetail> CreateAsync(CreatePostRequest request, long userId, CancellationToken ct)
    {
        await validator.ValidateAndThrowAsync(request, ct);
        var now = DateTime.UtcNow;
        var post = new Post { Title = request.Title.Trim(), Content = request.Content, UserId = userId, CreatedAt = now, UpdatedAt = now };
        await repository.AddPostAsync(post, ct);
        await repository.SaveAsync(ct);
        return Map(await FindAsync(post.Id, ct));
    }
    public async Task<PostDetail> UpdateAsync(long id, UpdatePostRequest request, long userId, CancellationToken ct)
    {
        await validator.ValidateAndThrowAsync(new(request.Title, request.Content), ct);
        var post = await FindAsync(id, ct);
        CheckOwner(post, userId);
        CheckVersion(post, request.UpdatedAt);
        post.Title = request.Title.Trim();
        post.Content = request.Content;
        post.UpdatedAt = DateTime.UtcNow;
        await repository.SaveAsync(ct);
        return Map(post);
    }
    public async Task DeleteAsync(long id, DateTime updatedAt, long userId, CancellationToken ct)
    {
        var post = await FindAsync(id, ct);
        CheckOwner(post, userId);
        CheckVersion(post, updatedAt);
        repository.RemovePost(post);
        await repository.SaveAsync(ct);
    }
    private static void CheckOwner(Post post, long userId)
    {
        if (post.UserId != userId) throw new DomainException(403, "작성자만 수정하거나 삭제할 수 있습니다.");
    }
    private static void CheckVersion(Post post, DateTime version)
    {
        if (post.UpdatedAt.Ticks != version.Ticks) throw new DomainException(409, "다른 요청에서 변경한 게시글입니다. 새로고침 후 다시 시도하세요.");
    }
}
