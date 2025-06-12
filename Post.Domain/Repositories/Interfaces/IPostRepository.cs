using Post.Domain.Entities;
using Post.Domain.Entities.Write;

namespace Post.Domain.Repositories.Interfaces;

public interface IPostRepository
{
    Task<Guid?> CreatePost(PostWriteEntity writeEntity);
    Task<bool> UpdatePost(PostWriteEntity writeEntity);
    Task<bool> UpdatePostCaption(Guid postId, string caption);
    Task<bool> DeletePost(Guid id);
    Task<bool> DeleteUserPosts(string userId);
    Task<PostWriteEntity?> GetPostById(Guid id);
    Task<IEnumerable<PostWriteEntity>> GetPostsByIds(IEnumerable<Guid> ids);
    Task<IEnumerable<PostWriteEntity>> GetPosts(int limit, int offset);
    Task<IEnumerable<PostWriteEntity>> GetUserPosts(string userId, int limit, int offset, bool unpublishedOnly = false);
}