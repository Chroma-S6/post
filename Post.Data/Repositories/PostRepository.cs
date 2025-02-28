using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Post.Data.DbContext;
using Post.Data.Dbo;
using Post.Domain.Entities;
using Post.Domain.Repositories.Interfaces;

namespace Post.Data.Repositories;

public class PostRepository(ApplicationDbContext context, IMapper mapper) : IPostRepository
{
    public async Task<Guid?> CreatePost(PostEntity entity)
    {
        context.Posts.Add(mapper.Map<PostDbo>(entity));
        return await context.SaveChangesAsync() >= 1 ? entity.Id : null;
    }

    public async Task<bool> UploadPost(PostEntity entity)
    {
        context.Posts.Add(mapper.Map<PostDbo>(entity));
        return await context.SaveChangesAsync() >= 1;
    }

    public async Task<bool> UpdatePost(PostEntity entity)
    {
        return await context.Posts.Where(x => x.Id == entity.Id)
            .ExecuteUpdateAsync(x => x
                .SetProperty(y => y.TextContent, entity.TextContent)) >= 1;
    }

    public async Task<bool> DeletePost(PostEntity entity)
    {
        return await context.Posts.Where(x => x.Id == entity.Id).ExecuteDeleteAsync() == 1;
    }

    public async Task<PostEntity?> GetPostsById(Guid id)
    {
        var post = await context.Posts
            .Where(p => p.Id == id)
            .FirstOrDefaultAsync();
        return mapper.Map<PostEntity>(post);
    }

    public async Task<IEnumerable<PostEntity>> GetPosts(int limit, int offset)
    {
        return await context.Posts
            .Skip(offset)
            .Take(limit)
            .Select(x => mapper.Map<PostEntity>(x))
            .ToListAsync();
    }
}