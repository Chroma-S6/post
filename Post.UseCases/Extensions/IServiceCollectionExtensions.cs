using Microsoft.Extensions.DependencyInjection;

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