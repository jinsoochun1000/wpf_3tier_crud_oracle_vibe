using System.Text.Json;
using BoardApp.Shared.Common;
using BoardApp.Shared.Dtos;
using Xunit;

namespace BoardApp.Tests;

public class SerializationTests
{
    [Fact]
    public void KoreanUtf8Serialization_RoundtripPreservesText()
    {
        var original = new PostDto
        {
            PostId = 100,
            Title = "한글 제목 테스트 (UTF-8)",
            Content = "안녕하세요! WPF + ASP.NET Core + Oracle 게시판 한글 테스트입니다.",
            AuthorName = "홍길동",
            UserId = 21,
            CreatedAt = DateTime.Now
        };

        var json = JsonSerializer.Serialize(original);
        var deserialized = JsonSerializer.Deserialize<PostDto>(json);

        Assert.NotNull(deserialized);
        Assert.Equal(original.Title, deserialized.Title);
        Assert.Equal(original.Content, deserialized.Content);
        Assert.Equal(original.AuthorName, deserialized.AuthorName);
    }

    [Fact]
    public void ApiResponse_OkAndFail_SerializeCorrectly()
    {
        var options = new JsonSerializerOptions
        {
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        var okResponse = ApiResponse<string>.Ok("데이터", "성공 메시지");
        var jsonOk = JsonSerializer.Serialize(okResponse, options);
        Assert.Contains("데이터", jsonOk);

        var failResponse = ApiResponse.Fail("실패 메시지", new List<string> { "에러1" });
        var jsonFail = JsonSerializer.Serialize(failResponse, options);
        Assert.Contains("실패 메시지", jsonFail);
    }
}
