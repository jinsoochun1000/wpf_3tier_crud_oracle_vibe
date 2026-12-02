using Board.Contracts;
using Board.Core;
using FluentValidation;
using Xunit;

namespace Board.Tests;

public sealed class ServiceTests
{
    [Theory]
    [InlineData("", "내용", false)]
    [InlineData("   ", "내용", false)]
    [InlineData("제목", "   ", false)]
    [InlineData("제목", "한글 내용", true)]
    public void ValidatesRequiredFields(string title, string content, bool expected) =>
        Assert.Equal(expected, new CreatePostValidator().Validate(new CreatePostRequest(title, content)).IsValid);
    [Fact]
    public void TitleLimitUsesUtf8Bytes()
    {
        var validator = new CreatePostValidator();
        Assert.True(validator.Validate(new CreatePostRequest(new string('가', 66) + "ab", "본문")).IsValid);
        Assert.False(validator.Validate(new CreatePostRequest(new string('가', 67), "본문")).IsValid);
    }
    [Fact]
    public void RejectsOverlongContent() => Assert.False(new CreatePostValidator().Validate(new CreatePostRequest("제목", new string('x', 100001))).IsValid);
    [Fact]
    public async Task LoginAcceptsHashedPasswordAndRejectsWrongPassword()
    {
        var repository = new FakeRepository();
        var password = new PasswordService();
        repository.User.Password = password.Hash("test-password");
        var service = new AuthService(repository, password);
        Assert.Equal(7, (await service.LoginAsync(new("tester", "test-password"), default)).Id);
        Assert.Equal(401, (await Assert.ThrowsAsync<DomainException>(() => service.LoginAsync(new("tester", "wrong"), default))).StatusCode);
        Assert.Equal(401, (await Assert.ThrowsAsync<DomainException>(() => service.LoginAsync(new("missing", "wrong"), default))).StatusCode);
    }
    [Fact]
    public async Task CreateTrimsTitleAndUsesAuthenticatedOwner()
    {
        var repository = new FakeRepository();
        var service = new PostService(repository, new CreatePostValidator());
        var result = await service.CreateAsync(new("  한글 제목  ", "내용\n둘째 줄"), 7, default);
        Assert.Equal("한글 제목", result.Title);
        Assert.Equal(7, result.AuthorId);
        Assert.Equal("내용\n둘째 줄", result.Content);
        Assert.Equal(1, repository.SaveCount);
    }
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task NonOwnerCannotMutate(bool delete)
    {
        var repository = new FakeRepository();
        var service = new PostService(repository, new CreatePostValidator());
        var exception = await Assert.ThrowsAsync<DomainException>(async () =>
        {
            if (delete) await service.DeleteAsync(1, repository.Post!.UpdatedAt, 99, default);
            else await service.UpdateAsync(1, new("변경", "내용", repository.Post!.UpdatedAt), 99, default);
        });
        Assert.Equal(403, exception.StatusCode);
        Assert.Equal(0, repository.SaveCount);
    }
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task StaleVersionCannotMutate(bool delete)
    {
        var repository = new FakeRepository();
        var service = new PostService(repository, new CreatePostValidator());
        var exception = await Assert.ThrowsAsync<DomainException>(async () =>
        {
            if (delete) await service.DeleteAsync(1, DateTime.MinValue, 7, default);
            else await service.UpdateAsync(1, new("변경", "내용", DateTime.MinValue), 7, default);
        });
        Assert.Equal(409, exception.StatusCode);
        Assert.Equal(0, repository.SaveCount);
    }
    [Fact]
    public async Task OwnerCanUpdateAndDelete()
    {
        var repository = new FakeRepository();
        var service = new PostService(repository, new CreatePostValidator());
        var updated = await service.UpdateAsync(1, new("수정", "수정 내용", repository.Post!.UpdatedAt), 7, default);
        Assert.Equal("수정", updated.Title);
        await service.DeleteAsync(1, updated.UpdatedAt, 7, default);
        Assert.Null(repository.Post);
        Assert.Equal(2, repository.SaveCount);
    }
    [Fact]
    public async Task MissingPostReturns404()
    {
        var repository = new FakeRepository { Post = null };
        Assert.Equal(404, (await Assert.ThrowsAsync<DomainException>(() => new PostService(repository, new CreatePostValidator()).GetAsync(99, default))).StatusCode);
    }
    [Fact]
    public async Task InvalidCreateDoesNotWrite()
    {
        var repository = new FakeRepository();
        await Assert.ThrowsAsync<ValidationException>(() => new PostService(repository, new CreatePostValidator()).CreateAsync(new("", ""), 7, default));
        Assert.Equal(0, repository.SaveCount);
    }
    private sealed class FakeRepository : IBoardRepository
    {
        public BoardUser User { get; } = new() { Id = 7, Username = "tester" };
        public Post? Post { get; set; } = new() { Id = 1, Title = "원본", Content = "본문", UserId = 7, User = new() { Username = "tester" }, UpdatedAt = new DateTime(2026, 1, 1) };
        public int SaveCount { get; private set; }
        public Task<BoardUser?> FindUserAsync(string username, CancellationToken ct) => Task.FromResult(username == User.Username ? User : null);
        public Task<IReadOnlyList<PostSummary>> ListAsync(CancellationToken ct) => Task.FromResult<IReadOnlyList<PostSummary>>([]);
        public Task<Post?> FindPostAsync(long id, CancellationToken ct) => Task.FromResult(Post?.Id == id ? Post : null);
        public Task AddPostAsync(Post post, CancellationToken ct) { post.Id = 2; post.User = User; Post = post; return Task.CompletedTask; }
        public void RemovePost(Post post) => Post = null;
        public Task SaveAsync(CancellationToken ct) { SaveCount++; return Task.CompletedTask; }
    }
}
