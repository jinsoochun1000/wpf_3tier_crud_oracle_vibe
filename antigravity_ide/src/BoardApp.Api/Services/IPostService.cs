using BoardApp.Shared.Common;
using BoardApp.Shared.Dtos;

namespace BoardApp.Api.Services;

public interface IPostService
{
    Task<ApiResponse<List<PostDto>>> GetAllPostsAsync(CancellationToken cancellationToken = default);
    Task<ApiResponse<PostDto>> GetPostByIdAsync(long postId, bool incrementView = true, CancellationToken cancellationToken = default);
    Task<ApiResponse<PostDto>> CreatePostAsync(CreatePostDto request, CancellationToken cancellationToken = default);
    Task<ApiResponse<PostDto>> UpdatePostAsync(long postId, UpdatePostDto request, CancellationToken cancellationToken = default);
    Task<ApiResponse> DeletePostAsync(long postId, CancellationToken cancellationToken = default);
}
