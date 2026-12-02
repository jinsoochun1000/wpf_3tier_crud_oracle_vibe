using BoardApp.Api.Validators;
using BoardApp.Shared.Dtos;
using Xunit;

namespace BoardApp.Tests;

public class ValidatorTests
{
    [Theory]
    [InlineData("", "test-password", false)]
    [InlineData("stk6", "", false)]
    [InlineData("stk6", "test-password", true)]
    public void LoginRequestValidator_ValidatesProperly(string username, string password, bool expectedValid)
    {
        var validator = new LoginRequestValidator();
        var request = new LoginRequestDto { Username = username, Password = password };
        var result = validator.Validate(request);
        Assert.Equal(expectedValid, result.IsValid);
    }

    [Theory]
    [InlineData("", "내용", 1, false)]
    [InlineData("제목", "", 1, false)]
    [InlineData("제목", "내용", 0, false)]
    [InlineData("제목", "내용", 1, true)]
    public void CreatePostValidator_ValidatesProperly(string title, string content, long userId, bool expectedValid)
    {
        var validator = new CreatePostValidator();
        var request = new CreatePostDto { Title = title, Content = content, UserId = userId };
        var result = validator.Validate(request);
        Assert.Equal(expectedValid, result.IsValid);
    }

    [Theory]
    [InlineData("", "내용", false)]
    [InlineData("제목", "", false)]
    [InlineData("제목", "내용", true)]
    public void UpdatePostValidator_ValidatesProperly(string title, string content, bool expectedValid)
    {
        var validator = new UpdatePostValidator();
        var request = new UpdatePostDto { Title = title, Content = content };
        var result = validator.Validate(request);
        Assert.Equal(expectedValid, result.IsValid);
    }
}
