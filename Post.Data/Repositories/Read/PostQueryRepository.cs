using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Post.Data.DbContext;
using Post.Data.Dbo;
using Post.Domain.Entities;
using Post.Domain.Repositories.Interfaces.Read;
using Post.Domain.Repositories.Interfaces.Write;

namespace Post.Data.Repositories.Read;

public class PostQueryRepository(ApplicationReadDbContext context, IMapper mapper, IFileCommandRepository fileCommandRepository)
    : IPostQueryRepository
{
    public async Task<PostEntity?> GetPostById(Guid id)
    {
        var project = await context.Posts.Where(p => p.Id == id)
            .AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
        return mapper.Map<PostEntity>(project);
    }

    public async Task<IEnumerable<PostEntity>> GetPostsByIds(IEnumerable<Guid> ids)
    {
        var posts = await context.Posts
            .Where(x => x.IsPublished)
            .Where(p => ids.Contains(p.Id))
            .Select(x => mapper.Map<PostEntity>(x))
            .AsNoTracking()
            .ToListAsync();

        return mapper.Map<IEnumerable<PostEntity>>(posts);
    }

    public async Task<IEnumerable<PostEntity>> GetPosts(int limit, int offset)
    {
        return await context.Posts
            .Where(x => x.IsPublished)
            .Skip(offset)
            .Take(limit)
            .Select(x => mapper.Map<PostEntity>(x))
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<IEnumerable<PostEntity>> GetUserPosts(string userId, int limit, int offset, bool unpublishedOnly)
    {
        IQueryable<PostDbo> query = context.Posts;

        query = !unpublishedOnly
            ? query.Where(x => x.OwnerUserId == userId)
            : query.Where(x => x.OwnerUserId == userId && !x.IsPublished);

        return await query
            .Skip(offset)
            .Take(limit)
            .Select(x => mapper.Map<PostEntity>(x))
            .AsNoTracking()
            .ToListAsync();
    }
}