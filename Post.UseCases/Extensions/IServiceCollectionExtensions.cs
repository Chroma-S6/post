using Microsoft.Extensions.DependencyInjection;
using Post.UseCases.Features.GetPostById;

namespace Post.UseCases.Extensions;

public static class IServiceCollectionExtension
{
    public static IServiceCollection AddLogic(this IServiceCollection collection)
    {
        collection.AddMediatR(configuration =>
        {
            configuration.RegisterServicesFromAssemblyContaining<GetPostByIdHandler>();
        });
        return collection;
    }
}