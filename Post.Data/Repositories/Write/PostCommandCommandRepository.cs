using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Post.Data.DbContext;
using Post.Data.Dbo;
using Post.Domain.Entities;
using Post.Domain.Repositories.Interfaces.Write;

namespace Post.Data.Repositories.Write;

public class PostCommandCommandRepository(ApplicationDbContext context, IMapper mapper, IFileRepository fileRepository)
    : IPostCommandRepository
{
    public async Task<Guid?> CreatePost(PostEntity entity)
    {
        var dbo = mapper.Map<PostDbo>(entity);

        context.Posts.Add(dbo);

        if (await context.SaveChangesAsync() < 1)
        {
            return null;
        }

        return dbo.Id;
    }

    public async Task<bool> UpdatePost(PostEntity entity)
    {
        var dbo = mapper.Map<PostDbo>(entity);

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
}