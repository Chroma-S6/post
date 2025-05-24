using MassTransit;
using Microsoft.EntityFrameworkCore;
using Post.Data.DbContext;
using Profile.Contract.Events;

namespace Post.Data.Consumers;

public class UserConsumer(ApplicationDbContext dbContext) : IConsumer<UserDeleted>
{
    public async Task Consume(ConsumeContext<UserDeleted> context)
    {
        var message = context.Message;
        await dbContext.Posts.Where(x => x.OwnerUserId == context.Message.Id).ExecuteDeleteAsync();

        var success = await dbContext.SaveChangesAsync() == 1;

        if (!success) throw new ApplicationException("Failed to update db with new post");
    }
}