namespace Board.Contracts;

public sealed record LoginRequest(string Username, string Password);
public sealed record TokenResponse(string AccessToken, long ExpiresIn, string TokenType);
public sealed record UserResponse(long Id, string Username);
public sealed record PostSummary(long Id, string Title, string Author, long AuthorId, DateTime CreatedAt, DateTime UpdatedAt);
public sealed record PostDetail(long Id, string Title, string Content, string Author, long AuthorId, DateTime CreatedAt, DateTime UpdatedAt);
public sealed record CreatePostRequest(string Title, string Content);
public sealed record UpdatePostRequest(string Title, string Content, DateTime UpdatedAt);
