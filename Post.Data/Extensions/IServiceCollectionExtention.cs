using Microsoft.Extensions.DependencyInjection;
using Post.Data.DbContext;
using Post.Data.Repositories;
using Post.Domain.Repositories.Interfaces;

namespace Post.Data.Extensions;

public static class IServiceCollectionExtension
{
    public static IServiceCollection AddData(this IServiceCollection collection)
    {
        collection.AddTransient<IPostRepository, PostRepository>();
        return collection.AddDbContext<ApplicationDbContext>();
    }
}