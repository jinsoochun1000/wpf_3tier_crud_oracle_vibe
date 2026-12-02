using BoardApp.Api.Data.Entities;

namespace BoardApp.Api.Data.Repositories;

public interface IPostRepository
{
    Task<List<Post>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Post?> GetByIdAsync(long postId, bool asNoTracking = true, CancellationToken cancellationToken = default);
    Task<Post> AddAsync(Post post, CancellationToken cancellationToken = default);
    Task UpdateAsync(Post post, CancellationToken cancellationToken = default);
    Task DeleteAsync(Post post, CancellationToken cancellationToken = default);
    Task IncrementViewCountAsync(long postId, CancellationToken cancellationToken = default);
}
