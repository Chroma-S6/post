using Post.Domain.Entities;

namespace Post.Domain.Repositories.Interfaces;

public interface IPostRepository
{
    Task<Guid?> CreatePost(PostEntity entity);
    Task<bool> UploadPost(PostEntity entity);
    Task<bool> UpdatePost(PostEntity entity);
    Task<bool> DeletePost(Guid id);
    Task<PostEntity?> GetPostById(Guid id);
    Task<IEnumerable<PostEntity>> GetPostsByIds(IEnumerable<Guid> ids);
    Task<IEnumerable<PostEntity>> GetPosts(int limit, int offset);
}