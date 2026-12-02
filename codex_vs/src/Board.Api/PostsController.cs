using System.Security.Claims;
using Board.Contracts;
using Board.Core;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Board.Api;

[ApiController]
[Authorize]
[Route("api/posts")]
[ProducesResponseType<ProblemDetails>(401)]
public sealed class PostsController(PostService service) : ControllerBase
{
    private long UserId => long.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<PostSummary>>> List(CancellationToken ct) => Ok(await service.ListAsync(ct));
    [HttpGet("{id:long}")]
    [ProducesResponseType<PostDetail>(200)]
    [ProducesResponseType<ProblemDetails>(404)]
    public async Task<ActionResult<PostDetail>> Get(long id, CancellationToken ct) => Ok(await service.GetAsync(id, ct));
    [HttpPost]
    [ProducesResponseType<PostDetail>(201)]
    [ProducesResponseType<ValidationProblemDetails>(400)]
    public async Task<ActionResult<PostDetail>> Create(CreatePostRequest request, CancellationToken ct)
    {
        var post = await service.CreateAsync(request, UserId, ct);
        return CreatedAtAction(nameof(Get), new { id = post.Id }, post);
    }
    [HttpPut("{id:long}")]
    [ProducesResponseType<PostDetail>(200)]
    [ProducesResponseType<ValidationProblemDetails>(400)]
    [ProducesResponseType<ProblemDetails>(403)]
    [ProducesResponseType<ProblemDetails>(404)]
    [ProducesResponseType<ProblemDetails>(409)]
    public async Task<ActionResult<PostDetail>> Update(long id, UpdatePostRequest request, CancellationToken ct) =>
        Ok(await service.UpdateAsync(id, request, UserId, ct));
    [HttpDelete("{id:long}")]
    [ProducesResponseType(204)]
    [ProducesResponseType<ProblemDetails>(403)]
    [ProducesResponseType<ProblemDetails>(404)]
    [ProducesResponseType<ProblemDetails>(409)]
    public async Task<IActionResult> Delete(long id, [FromQuery] DateTime updatedAt, CancellationToken ct)
    {
        await service.DeleteAsync(id, updatedAt, UserId, ct);
        return NoContent();
    }
}
