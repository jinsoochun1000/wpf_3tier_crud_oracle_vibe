using BoardApp.Api.Data.Entities;
using BoardApp.Api.Data.Repositories;
using BoardApp.Shared.Common;
using BoardApp.Shared.Dtos;

namespace BoardApp.Api.Services;

public class PostService : IPostService
{
    private readonly IPostRepository _postRepository;
    private readonly IUserRepository _userRepository;
    private readonly ILogger<PostService> _logger;

    public PostService(
        IPostRepository postRepository,
        IUserRepository userRepository,
        ILogger<PostService> logger)
    {
        _postRepository = postRepository;
        _userRepository = userRepository;
        _logger = logger;
    }

    public async Task<ApiResponse<List<PostDto>>> GetAllPostsAsync(CancellationToken cancellationToken = default)
    {
        var posts = await _postRepository.GetAllAsync(cancellationToken);
        var dtos = posts.Select(MapToDto).ToList();
        return ApiResponse<List<PostDto>>.Ok(dtos, "게시글 목록을 성공적으로 조회했습니다.");
    }

    public async Task<ApiResponse<PostDto>> GetPostByIdAsync(long postId, bool incrementView = true, CancellationToken cancellationToken = default)
    {
        var post = await _postRepository.GetByIdAsync(postId, asNoTracking: true, cancellationToken);
        if (post == null)
        {
            return ApiResponse<PostDto>.Fail("해당 게시글을 찾을 수 없습니다.");
        }

        if (incrementView)
        {
            await _postRepository.IncrementViewCountAsync(postId, cancellationToken);
            post.ViewCount += 1;
        }

        return ApiResponse<PostDto>.Ok(MapToDto(post), "게시글 상세 정보를 성공적으로 조회했습니다.");
    }

    public async Task<ApiResponse<PostDto>> CreatePostAsync(CreatePostDto request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
        {
            return ApiResponse<PostDto>.Fail("제목을 입력해주세요.");
        }

        if (string.IsNullOrWhiteSpace(request.Content))
        {
            return ApiResponse<PostDto>.Fail("내용을 입력해주세요.");
        }

        var user = await _userRepository.GetByIdAsync(request.UserId, cancellationToken);
        if (user == null)
        {
            return ApiResponse<PostDto>.Fail("유효하지 않은 사용자입니다.");
        }

        var post = new Post
        {
            Title = request.Title.Trim(),
            Content = request.Content,
            UserId = request.UserId,
            ViewCount = 0,
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now
        };

        var created = await _postRepository.AddAsync(post, cancellationToken);
        _logger.LogInformation("Post {PostId} created by user {UserId}", created.PostId, created.UserId);

        var dto = MapToDto(created);
        dto.AuthorName = user.Username;

        return ApiResponse<PostDto>.Ok(dto, "게시글이 성공적으로 등록되었습니다.");
    }

    public async Task<ApiResponse<PostDto>> UpdatePostAsync(long postId, UpdatePostDto request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
        {
            return ApiResponse<PostDto>.Fail("제목을 입력해주세요.");
        }

        if (string.IsNullOrWhiteSpace(request.Content))
        {
            return ApiResponse<PostDto>.Fail("내용을 입력해주세요.");
        }

        var post = await _postRepository.GetByIdAsync(postId, asNoTracking: false, cancellationToken);
        if (post == null)
        {
            return ApiResponse<PostDto>.Fail("수정할 게시글을 찾을 수 없습니다.");
        }

        post.Title = request.Title.Trim();
        post.Content = request.Content;
        post.UpdatedAt = DateTime.Now;

        await _postRepository.UpdateAsync(post, cancellationToken);
        _logger.LogInformation("Post {PostId} updated successfully", postId);

        return ApiResponse<PostDto>.Ok(MapToDto(post), "게시글이 성공적으로 수정되었습니다.");
    }

    public async Task<ApiResponse> DeletePostAsync(long postId, CancellationToken cancellationToken = default)
    {
        var post = await _postRepository.GetByIdAsync(postId, asNoTracking: false, cancellationToken);
        if (post == null)
        {
            return ApiResponse.Fail("삭제할 게시글을 찾을 수 없습니다.");
        }

        await _postRepository.DeleteAsync(post, cancellationToken);
        _logger.LogInformation("Post {PostId} deleted successfully", postId);

        return ApiResponse.Ok("게시글이 성공적으로 삭제되었습니다.");
    }

    private static PostDto MapToDto(Post post)
    {
        return new PostDto
        {
            PostId = post.PostId,
            Title = post.Title,
            Content = post.Content,
            UserId = post.UserId,
            AuthorName = post.User != null ? post.User.Username : $"User {post.UserId}",
            ViewCount = post.ViewCount,
            CreatedAt = post.CreatedAt,
            UpdatedAt = post.UpdatedAt
        };
    }
}
