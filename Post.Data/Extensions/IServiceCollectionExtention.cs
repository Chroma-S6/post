using Common;
using Common.Storage;
using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Minio;
using Post.Data.Consumers;
using Post.Data.DbContext;
using Post.Data.Repositories;
using Post.Domain.Repositories.Interfaces;

namespace Post.Data.Extensions;

public static class IServiceCollectionExtension
{
    public static IServiceCollection AddData(this IServiceCollection collection, IConfiguration configuration, bool isDevelopment)
    {
        collection.AddTransient<IPostRepository, PostRepository>();
        collection.AddTransient<IFileRepository, FileRepository>();
        collection.Configure<PostgresOptions>(configuration.GetSection(PostgresOptions.Key));
        collection.Configure<StorageOptions>(configuration.GetSection(StorageOptions.Key));

        collection.AddMassTransit(x =>
        {
            x.AddConsumer<PostCreatedConsumer>();
            x.UsingRabbitMq((context, cfg) => cfg.ConfigureEndpoints(context));
        });

        collection.AddMinio(configureClient => configureClient
            .WithEndpoint(configuration["Storage:Endpoint"], 9000)
            .WithCredentials(configuration["Storage:AccessKey"], configuration["Storage:SecretKey"])
            .WithSSL(!isDevelopment)
            .Build());

        return collection.AddDbContext<ApplicationDbContext>();
    }
}