using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using BoardApp.Shared.Common;
using BoardApp.Shared.Dtos;

namespace BoardApp.Client.Services;

public class ApiClientService : IApiClientService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly JsonSerializerOptions _jsonOptions;

    public string BaseUrl { get; set; } = "http://localhost:5171";

    public ApiClientService(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };
    }

    private HttpClient CreateClient()
    {
        var client = _httpClientFactory.CreateClient("BoardApiClient");
        var baseUri = BaseUrl.TrimEnd('/') + "/";
        client.BaseAddress = new Uri(baseUri);
        return client;
    }

    public async Task<ApiResponse<LoginResponseDto>> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken = default)
    {
        try
        {
            var client = CreateClient();
            var response = await client.PostAsJsonAsync("api/auth/login", request, cancellationToken);
            var content = await response.Content.ReadFromJsonAsync<ApiResponse<LoginResponseDto>>(_jsonOptions, cancellationToken);
            return content ?? ApiResponse<LoginResponseDto>.Fail("서버 응답을 역직렬화할 수 없습니다.");
        }
        catch (HttpRequestException ex)
        {
            return ApiResponse<LoginResponseDto>.Fail($"서버 연결 오류: {ex.Message}");
        }
        catch (Exception ex)
        {
            return ApiResponse<LoginResponseDto>.Fail($"로그인 요청 실패: {ex.Message}");
        }
    }

    public async Task<ApiResponse<List<PostDto>>> GetPostsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var client = CreateClient();
            var response = await client.GetAsync("api/posts", cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                var errContent = await response.Content.ReadFromJsonAsync<ApiResponse<List<PostDto>>>(_jsonOptions, cancellationToken);
                return errContent ?? ApiResponse<List<PostDto>>.Fail($"목록 조회 실패: {response.StatusCode}");
            }
            var content = await response.Content.ReadFromJsonAsync<ApiResponse<List<PostDto>>>(_jsonOptions, cancellationToken);
            return content ?? ApiResponse<List<PostDto>>.Fail("서버 응답이 비어있습니다.");
        }
        catch (HttpRequestException ex)
        {
            return ApiResponse<List<PostDto>>.Fail($"서버 연결 오류: {ex.Message}");
        }
        catch (Exception ex)
        {
            return ApiResponse<List<PostDto>>.Fail($"게시글 목록 조회 실패: {ex.Message}");
        }
    }

    public async Task<ApiResponse<PostDto>> GetPostByIdAsync(long postId, CancellationToken cancellationToken = default)
    {
        try
        {
            var client = CreateClient();
            var response = await client.GetAsync($"api/posts/{postId}", cancellationToken);
            var content = await response.Content.ReadFromJsonAsync<ApiResponse<PostDto>>(_jsonOptions, cancellationToken);
            return content ?? ApiResponse<PostDto>.Fail("게시글 상세 조회 응답이 비어있습니다.");
        }
        catch (HttpRequestException ex)
        {
            return ApiResponse<PostDto>.Fail($"서버 연결 오류: {ex.Message}");
        }
        catch (Exception ex)
        {
            return ApiResponse<PostDto>.Fail($"게시글 상세 조회 실패: {ex.Message}");
        }
    }

    public async Task<ApiResponse<PostDto>> CreatePostAsync(CreatePostDto request, CancellationToken cancellationToken = default)
    {
        try
        {
            var client = CreateClient();
            var response = await client.PostAsJsonAsync("api/posts", request, cancellationToken);
            var content = await response.Content.ReadFromJsonAsync<ApiResponse<PostDto>>(_jsonOptions, cancellationToken);
            return content ?? ApiResponse<PostDto>.Fail("게시글 등록 응답이 비어있습니다.");
        }
        catch (HttpRequestException ex)
        {
            return ApiResponse<PostDto>.Fail($"서버 연결 오류: {ex.Message}");
        }
        catch (Exception ex)
        {
            return ApiResponse<PostDto>.Fail($"게시글 등록 실패: {ex.Message}");
        }
    }

    public async Task<ApiResponse<PostDto>> UpdatePostAsync(long postId, UpdatePostDto request, CancellationToken cancellationToken = default)
    {
        try
        {
            var client = CreateClient();
            var response = await client.PutAsJsonAsync($"api/posts/{postId}", request, cancellationToken);
            var content = await response.Content.ReadFromJsonAsync<ApiResponse<PostDto>>(_jsonOptions, cancellationToken);
            return content ?? ApiResponse<PostDto>.Fail("게시글 수정 응답이 비어있습니다.");
        }
        catch (HttpRequestException ex)
        {
            return ApiResponse<PostDto>.Fail($"서버 연결 오류: {ex.Message}");
        }
        catch (Exception ex)
        {
            return ApiResponse<PostDto>.Fail($"게시글 수정 실패: {ex.Message}");
        }
    }

    public async Task<ApiResponse> DeletePostAsync(long postId, CancellationToken cancellationToken = default)
    {
        try
        {
            var client = CreateClient();
            var response = await client.DeleteAsync($"api/posts/{postId}", cancellationToken);
            var content = await response.Content.ReadFromJsonAsync<ApiResponse>(_jsonOptions, cancellationToken);
            return content ?? ApiResponse.Fail("게시글 삭제 응답이 비어있습니다.");
        }
        catch (HttpRequestException ex)
        {
            return ApiResponse.Fail($"서버 연결 오류: {ex.Message}");
        }
        catch (Exception ex)
        {
            return ApiResponse.Fail($"게시글 삭제 실패: {ex.Message}");
        }
    }
}

