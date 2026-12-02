using System.Security.Claims;
using Board.Contracts;
using Board.Core;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Board.Api;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(AuthService service) : ControllerBase
{
    [HttpPost("login")]
    [EnableRateLimiting("login")]
    [ProducesResponseType<TokenResponse>(200)]
    [ProducesResponseType<ProblemDetails>(401)]
    [ProducesResponseType<ProblemDetails>(429)]
    public async Task<IActionResult> Login(LoginRequest request, CancellationToken ct)
    {
        var user = await service.LoginAsync(request, ct);
        var principal = new ClaimsPrincipal(new ClaimsIdentity([
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username)
        ], BearerTokenDefaults.AuthenticationScheme));
        return SignIn(principal, BearerTokenDefaults.AuthenticationScheme);
    }
    [Authorize]
    [HttpGet("me")]
    public ActionResult<UserResponse> Me() => new UserResponse(long.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!), User.Identity!.Name!);
}
