using Post.Domain.Entities;

namespace Post.Domain.Repositories.Interfaces;

public interface IPostRepository
{
    Task<Guid?> CreatePost(PostEntity entity);
    Task<bool> UpdatePost(PostEntity entity);
    Task<bool> UpdatePostCaption(Guid postId, string caption);
    Task<bool> DeletePost(Guid id);
    Task<bool> DeleteUserPosts(string userId);
    Task<PostEntity?> GetPostById(Guid id);
    Task<IEnumerable<PostEntity>> GetPostsByIds(IEnumerable<Guid> ids);
    Task<IEnumerable<PostEntity>> GetPosts(int limit, int offset);
    Task<IEnumerable<PostEntity>> GetUserPosts(string userId, int limit, int offset, bool unpublishedOnly = false);
}