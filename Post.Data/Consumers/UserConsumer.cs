using MassTransit;
using Post.Contract.Events;
using Post.Data.DbContext;
using Post.Domain.Repositories.Interfaces;
using Profile.Contract.Events;

namespace Post.Data.Consumers;

public class UserConsumer(IPostRepository postRepository) : IConsumer<UserToBeDeleted>
{
    public async Task Consume(ConsumeContext<UserToBeDeleted> context)
    {
        var message = context.Message;

        var success = await postRepository.DeleteUserPosts(message.Id);

        if (!success) throw new ApplicationException("Failed to remove all posts of user.");

        await context.Publish(new PostUserDataDeleted(message.Id));
    }
}