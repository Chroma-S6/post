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

    public async Task<bool> DeletePost(Guid id)
    {
        return await context.Posts.Where(x => x.Id == id).ExecuteDeleteAsync() == 1;
    }

    public async Task<PostEntity?> GetPostById(Guid id)
    {
        var project = await context.Posts.Where(p => p.Id == id)
            .Include(p => p.Tags)
            .FirstOrDefaultAsync(p => p.Id == id);;
        return mapper.Map<PostEntity>(project);
    }

    public async Task<IEnumerable<PostEntity>> GetPostsByIds(IEnumerable<Guid> ids)
    {
        var posts = await context.Posts
            .Where(p => ids.Contains(p.Id))
            .Select(x => mapper.Map<PostEntity>(x))
            .ToListAsync();

        return mapper.Map<IEnumerable<PostEntity>>(posts);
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