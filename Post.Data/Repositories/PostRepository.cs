using AutoMapper;
using Post.Data.DbContext;
using Post.Domain.Entities;
using Post.Domain.Repositories.Interfaces;

namespace Post.Data.Repositories;

public class PostRepository(ApplicationDbContext context, IMapper mapper) : IPostRepository
{
    public async Task<Guid> CreatePost(PostEntity entity)
    {
        throw new NotImplementedException();
    }

    public async Task<bool> UpdatePost(PostEntity entity)
    {
        throw new NotImplementedException();
    }

    public async Task<bool> DeletePost(PostEntity entity)
    {
        throw new NotImplementedException();
    }
}