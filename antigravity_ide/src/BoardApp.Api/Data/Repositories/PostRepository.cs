using BoardApp.Api.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace BoardApp.Api.Data.Repositories;

public class PostRepository : IPostRepository
{
    private readonly BoardDbContext _dbContext;

    public PostRepository(BoardDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<Post>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.Posts
            .AsNoTracking()
            .Include(p => p.User)
            .OrderByDescending(p => p.PostId)
            .ToListAsync(cancellationToken);
    }

    public async Task<Post?> GetByIdAsync(long postId, bool asNoTracking = true, CancellationToken cancellationToken = default)
    {
        var query = _dbContext.Posts.Include(p => p.User).AsQueryable();
        if (asNoTracking)
        {
            query = query.AsNoTracking();
        }
        return await query.FirstOrDefaultAsync(p => p.PostId == postId, cancellationToken);
    }

    public async Task<Post> AddAsync(Post post, CancellationToken cancellationToken = default)
    {
        await _dbContext.Posts.AddAsync(post, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return post;
    }

    public async Task UpdateAsync(Post post, CancellationToken cancellationToken = default)
    {
        _dbContext.Posts.Update(post);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Post post, CancellationToken cancellationToken = default)
    {
        _dbContext.Posts.Remove(post);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task IncrementViewCountAsync(long postId, CancellationToken cancellationToken = default)
    {
        var post = await _dbContext.Posts.FirstOrDefaultAsync(p => p.PostId == postId, cancellationToken);
        if (post != null)
        {
            post.ViewCount += 1;
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
