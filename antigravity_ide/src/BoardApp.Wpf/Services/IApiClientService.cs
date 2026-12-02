using BoardApp.Shared.Common;
using BoardApp.Shared.Dtos;

namespace BoardApp.Client.Services;

public interface IApiClientService
{
    string BaseUrl { get; set; }
    Task<ApiResponse<LoginResponseDto>> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken = default);
    Task<ApiResponse<List<PostDto>>> GetPostsAsync(CancellationToken cancellationToken = default);
    Task<ApiResponse<PostDto>> GetPostByIdAsync(long postId, CancellationToken cancellationToken = default);
    Task<ApiResponse<PostDto>> CreatePostAsync(CreatePostDto request, CancellationToken cancellationToken = default);
    Task<ApiResponse<PostDto>> UpdatePostAsync(long postId, UpdatePostDto request, CancellationToken cancellationToken = default);
    Task<ApiResponse> DeletePostAsync(long postId, CancellationToken cancellationToken = default);
}

