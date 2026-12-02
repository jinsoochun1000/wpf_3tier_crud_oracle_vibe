using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Board.Contracts;

namespace Board.Desktop.Services;

public sealed class SessionState
{
    public string? Token { get; set; }
    public UserResponse? User { get; set; }
    public void Clear() { Token = null; User = null; }
}
public sealed class ApiException(HttpStatusCode statusCode, string message) : Exception(message)
{
    public HttpStatusCode StatusCode { get; } = statusCode;
}
public sealed class BoardApiClient(HttpClient client, SessionState session)
{
    public async Task LoginAsync(LoginRequest request, CancellationToken ct)
    {
        session.Clear();
        var token = await SendAsync<TokenResponse>(HttpMethod.Post, "api/auth/login", request, ct);
        session.Token = token.AccessToken;
        try { session.User = await SendAsync<UserResponse>(HttpMethod.Get, "api/auth/me", null, ct); }
        catch { session.Clear(); throw; }
    }
    public Task<List<PostSummary>> ListAsync(CancellationToken ct) => SendAsync<List<PostSummary>>(HttpMethod.Get, "api/posts", null, ct);
    public Task<PostDetail> GetAsync(long id, CancellationToken ct) => SendAsync<PostDetail>(HttpMethod.Get, $"api/posts/{id}", null, ct);
    public Task<PostDetail> CreateAsync(CreatePostRequest request, CancellationToken ct) => SendAsync<PostDetail>(HttpMethod.Post, "api/posts", request, ct);
    public Task<PostDetail> UpdateAsync(long id, UpdatePostRequest request, CancellationToken ct) => SendAsync<PostDetail>(HttpMethod.Put, $"api/posts/{id}", request, ct);
    public async Task DeleteAsync(long id, DateTime updatedAt, CancellationToken ct) =>
        await SendAsync<object>(HttpMethod.Delete, $"api/posts/{id}?updatedAt={Uri.EscapeDataString(updatedAt.ToString("O"))}", null, ct);
    private async Task<T> SendAsync<T>(HttpMethod method, string path, object? body, CancellationToken ct)
    {
        using var request = new HttpRequestMessage(method, path);
        if (session.Token is not null) request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", session.Token);
        if (body is not null) request.Content = JsonContent.Create(body);
        using var response = await client.SendAsync(request, ct);
        if (!response.IsSuccessStatusCode)
        {
            var message = $"요청에 실패했습니다. (HTTP {(int)response.StatusCode})";
            try
            {
                using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync(ct));
                if (doc.RootElement.TryGetProperty("title", out var title)) message = title.GetString() ?? message;
                if (doc.RootElement.TryGetProperty("errors", out var errors))
                    message = string.Join(Environment.NewLine, errors.EnumerateObject().SelectMany(x => x.Value.EnumerateArray()).Select(x => x.GetString()));
            }
            catch (JsonException) { }
            throw new ApiException(response.StatusCode, message);
        }
        if (response.StatusCode == HttpStatusCode.NoContent) return default!;
        return await response.Content.ReadFromJsonAsync<T>(ct) ?? throw new HttpRequestException("서버 응답이 비어 있습니다.");
    }
}
