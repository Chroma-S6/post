using Post.Domain.Entities;

namespace Post.Domain.Repositories.Interfaces.Read;

public interface IPostQueryRepository
{
    Task<PostEntity?> GetPostById(Guid id);
    Task<IEnumerable<PostEntity>> GetPostsByIds(IEnumerable<Guid> ids);
    Task<IEnumerable<PostEntity>> GetPosts(int limit, int offset);
    Task<IEnumerable<PostEntity>> GetUserPosts(string userId, int limit, int offset, bool unpublishedOnly = false);
}