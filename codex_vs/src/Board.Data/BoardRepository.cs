using Board.Contracts;
using Board.Core;
using Microsoft.EntityFrameworkCore;

namespace Board.Data;

public sealed class BoardRepository(BoardDbContext db) : IBoardRepository
{
    public Task<BoardUser?> FindUserAsync(string username, CancellationToken ct) => db.Users.AsNoTracking().SingleOrDefaultAsync(x => x.Username == username, ct);
    public async Task<IReadOnlyList<PostSummary>> ListAsync(CancellationToken ct) => await db.Posts.AsNoTracking()
        .OrderByDescending(x => x.CreatedAt).ThenByDescending(x => x.Id)
        .Select(x => new PostSummary(x.Id, x.Title, x.User.Username, x.UserId, x.CreatedAt, x.UpdatedAt)).ToListAsync(ct);
    public Task<Post?> FindPostAsync(long id, CancellationToken ct) => db.Posts.Include(x => x.User).SingleOrDefaultAsync(x => x.Id == id, ct);
    public async Task AddPostAsync(Post post, CancellationToken ct) => await db.Posts.AddAsync(post, ct);
    public void RemovePost(Post post) => db.Posts.Remove(post);
    public async Task SaveAsync(CancellationToken ct) => await db.SaveChangesAsync(ct);
}
