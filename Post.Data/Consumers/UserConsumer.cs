using MassTransit;
using Post.Data.DbContext;
using Post.Domain.Repositories.Interfaces;
using Profile.Contract.Events;

namespace Post.Data.Consumers;

public class UserConsumer(IPostRepository postRepository) : IConsumer<UserDeleted>
{
    public async Task Consume(ConsumeContext<UserDeleted> context)
    {
        var message = context.Message;

        var success = await postRepository.DeleteUserPosts(context.Message.Id);

        if (!success) throw new ApplicationException("Failed to remove all posts of user.");
    }
}