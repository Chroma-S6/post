using Post.Domain.Entities;

namespace Post.Domain.Repositories.Interfaces.Write;

public interface IPostCommandRepository
{
    Task<PostEntity?> GetPostById(Guid id);
    Task<Guid?> CreatePost(PostEntity entity);
    Task<bool> UpdatePost(PostEntity entity);
    Task<bool> UpdatePostCaption(Guid postId, string caption);
    Task<bool> DeletePost(Guid id);
    Task<bool> DeleteUserPosts(string userId);
  }