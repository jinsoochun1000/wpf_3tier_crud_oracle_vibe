using BoardApp.Api.Data.Entities;
using BoardApp.Api.Data.Repositories;
using BoardApp.Api.Services;
using BoardApp.Shared.Dtos;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace BoardApp.Tests;

public class MockPostRepository : IPostRepository
{
    public List<Post> Posts { get; } = new();

    public Task<List<Post>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult(Posts.OrderByDescending(p => p.PostId).ToList());
    }

    public Task<Post?> GetByIdAsync(long postId, bool asNoTracking = true, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(Posts.FirstOrDefault(p => p.PostId == postId));
    }

    public Task<Post> AddAsync(Post post, CancellationToken cancellationToken = default)
    {
        post.PostId = Posts.Count > 0 ? Posts.Max(p => p.PostId) + 1 : 1;
        Posts.Add(post);
        return Task.FromResult(post);
    }

    public Task UpdateAsync(Post post, CancellationToken cancellationToken = default)
    {
        var existing = Posts.FirstOrDefault(p => p.PostId == post.PostId);
        if (existing != null)
        {
            existing.Title = post.Title;
            existing.Content = post.Content;
            existing.UpdatedAt = post.UpdatedAt;
        }
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Post post, CancellationToken cancellationToken = default)
    {
        Posts.RemoveAll(p => p.PostId == post.PostId);
        return Task.CompletedTask;
    }

    public Task IncrementViewCountAsync(long postId, CancellationToken cancellationToken = default)
    {
        var post = Posts.FirstOrDefault(p => p.PostId == postId);
        if (post != null)
        {
            post.ViewCount += 1;
        }
        return Task.CompletedTask;
    }
}

public class PostServiceTests
{
    [Fact]
    public async Task GetAllPostsAsync_ReturnsAllPostsOrdered()
    {
        // Arrange
        var postRepo = new MockPostRepository();
        postRepo.Posts.Add(new Post { PostId = 1, Title = "글1", Content = "내용1", UserId = 1, ViewCount = 5 });
        postRepo.Posts.Add(new Post { PostId = 2, Title = "글2", Content = "내용2", UserId = 1, ViewCount = 10 });

        var userRepo = new MockUserRepository(new List<User> { new() { UserId = 1, Username = "stk6" } });
        var service = new PostService(postRepo, userRepo, NullLogger<PostService>.Instance);

        // Act
        var result = await service.GetAllPostsAsync();

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.Equal(2, result.Data.Count);
        Assert.Equal(2, result.Data[0].PostId); // Descending order
    }

    [Fact]
    public async Task CreatePostAsync_WithValidData_CreatesAndReturnsPost()
    {
        // Arrange
        var postRepo = new MockPostRepository();
        var userRepo = new MockUserRepository(new List<User> { new() { UserId = 1, Username = "stk6" } });
        var service = new PostService(postRepo, userRepo, NullLogger<PostService>.Instance);

        var request = new CreatePostDto
        {
            Title = "새로운 튜토리얼 게시글",
            Content = "WPF + Oracle 연동 테스트 내용",
            UserId = 1
        };

        // Act
        var result = await service.CreatePostAsync(request);

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.Equal("새로운 튜토리얼 게시글", result.Data.Title);
        Assert.Single(postRepo.Posts);
        Assert.Equal(0, result.Data.ViewCount);
    }

    [Fact]
    public async Task UpdatePostAsync_WithValidData_UpdatesPost()
    {
        // Arrange
        var postRepo = new MockPostRepository();
        postRepo.Posts.Add(new Post { PostId = 1, Title = "원래 제목", Content = "원래 내용", UserId = 1 });
        var userRepo = new MockUserRepository(new List<User> { new() { UserId = 1, Username = "stk6" } });
        var service = new PostService(postRepo, userRepo, NullLogger<PostService>.Instance);

        var updateDto = new UpdatePostDto
        {
            Title = "수정된 제목",
            Content = "수정된 내용"
        };

        // Act
        var result = await service.UpdatePostAsync(1, updateDto);

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.Equal("수정된 제목", result.Data.Title);
        Assert.Equal("수정된 내용", result.Data.Content);
        Assert.Equal("수정된 제목", postRepo.Posts[0].Title);
    }

    [Fact]
    public async Task DeletePostAsync_ExistingPost_RemovesPost()
    {
        // Arrange
        var postRepo = new MockPostRepository();
        postRepo.Posts.Add(new Post { PostId = 1, Title = "삭제할 글", Content = "내용", UserId = 1 });
        var userRepo = new MockUserRepository(new List<User> { new() { UserId = 1, Username = "stk6" } });
        var service = new PostService(postRepo, userRepo, NullLogger<PostService>.Instance);

        // Act
        var result = await service.DeletePostAsync(1);

        // Assert
        Assert.True(result.Success);
        Assert.Empty(postRepo.Posts);
    }
}
