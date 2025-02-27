using Post.Domain.Entities;

namespace Post.Domain.Repositories.Interfaces;

public interface IPostRepository
{
    public Task<Guid> CreatePost(PostEntity entity);
    public Task<bool> UpdatePost(PostEntity entity);
    public Task<bool> DeletePost(PostEntity entity);

}