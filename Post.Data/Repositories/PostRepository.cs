using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Post.Data.DbContext;
using Post.Data.Dbo;
using Post.Domain.Entities;
using Post.Domain.Entities.Write;
using Post.Domain.Repositories.Interfaces;

namespace Post.Data.Repositories;

public class PostRepository(ApplicationDbContext context, IMapper mapper, IFileRepository fileRepository)
    : IPostRepository
{
    public async Task<Guid?> CreatePost(PostWriteEntity writeEntity)
    {
        var dbo = mapper.Map<PostDbo>(writeEntity);

        context.Posts.Add(dbo);

        if (await context.SaveChangesAsync() < 1)
        {
            return null;
        }

        return dbo.Id;
    }

    public async Task<bool> UpdatePost(PostWriteEntity writeEntity)
    {
        var dbo = mapper.Map<PostDbo>(writeEntity);

        context.Posts.Update(dbo);

        return await context.SaveChangesAsync() >= 1;
    }

    public async Task<bool> UpdatePostCaption(Guid postId, string caption)
    {
        return await context.Posts.Where(x => x.Id == postId)
            .ExecuteUpdateAsync(x => x.SetProperty(y => y.Caption, caption)) >= 1;
    }

    public async Task<bool> DeletePost(Guid id)
    {
        return await fileRepository.DeleteAllFiles(id) &&
               await context.Posts.Where(x => x.Id == id).ExecuteDeleteAsync() == 1;
    }

    public async Task<bool> DeleteUserPosts(string userId)
    {
        var query = context.Posts.Where(x => x.OwnerUserId == userId);

        foreach (var postDbo in query)
        {
            if (!await fileRepository.DeleteAllFiles(postDbo.Id))
            {
                return false;
            }
        }

        await query.ExecuteDeleteAsync();
        return true;
    }

    public async Task<PostWriteEntity?> GetPostById(Guid id)
    {
        var project = await context.Posts.Where(p => p.Id == id)
            .AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
        return mapper.Map<PostWriteEntity>(project);
    }

    public async Task<IEnumerable<PostWriteEntity>> GetPostsByIds(IEnumerable<Guid> ids)
    {
        var posts = await context.Posts
            .Where(x => x.IsPublished)
            .Where(p => ids.Contains(p.Id))
            .Select(x => mapper.Map<PostWriteEntity>(x))
            .AsNoTracking()
            .ToListAsync();

        return mapper.Map<IEnumerable<PostWriteEntity>>(posts);
    }

    public async Task<IEnumerable<PostWriteEntity>> GetPosts(int limit, int offset)
    {
        return await context.Posts
            .Where(x => x.IsPublished)
            .Skip(offset)
            .Take(limit)
            .Select(x => mapper.Map<PostWriteEntity>(x))
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<IEnumerable<PostWriteEntity>> GetUserPosts(string userId, int limit, int offset, bool unpublishedOnly)
    {
        IQueryable<PostDbo> query = context.Posts;

        query = !unpublishedOnly
            ? query.Where(x => x.OwnerUserId == userId)
            : query.Where(x => x.OwnerUserId == userId && !x.IsPublished);

        return await query
            .Skip(offset)
            .Take(limit)
            .Select(x => mapper.Map<PostWriteEntity>(x))
            .AsNoTracking()
            .ToListAsync();
    }
}