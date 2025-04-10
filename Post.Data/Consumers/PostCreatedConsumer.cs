using MassTransit;
using Post.Contract;
using Post.Contract.Events;

namespace Post.Data.Consumers;

public class PostCreatedConsumer : IConsumer<IPostCreated>
{
    public async Task Consume(ConsumeContext<IPostCreated> context)
    {
        throw new NotImplementedException();
    }
}