using Common;
using Common.Messaging;
using Common.Storage;
using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Minio;
using Post.Data.Consumers;
using Post.Data.DbContext;
using Post.Data.Repositories;
using Post.Data.Repositories.Read;
using Post.Data.Repositories.Write;
using Post.Domain.Repositories.Interfaces;
using Post.Domain.Repositories.Interfaces.Read;
using Post.Domain.Repositories.Interfaces.Write;

namespace Post.Data.Extensions;

public static class IServiceCollectionExtension
{
    public static IServiceCollection AddData(this IServiceCollection collection, IConfiguration configuration,
        bool isDevelopment)
    {
        collection.AddTransient<IPostCommandRepository, PostCommandRepository>();
        collection.AddTransient<IPostQueryRepository, PostQueryRepository>();
        collection.AddTransient<IFileCommandRepository, FileCommandRepository>();
        collection.AddTransient<IFileQueryRepository, FileQueryRepository>();
        collection.Configure<PostgresOptions>(configuration.GetSection(PostgresOptions.Key));
        collection.Configure<StorageOptions>(configuration.GetSection(StorageOptions.Key));

        collection.AddMessaging(configuration, x =>
        {
            x.AddConfigureEndpointsCallback((_, _, cfg) => { cfg.UseMessageRetry(r => r.Immediate(5)); });
            x.AddConsumer<PostUserConsumer>();
        });

        var storageOptions = configuration.GetSection(StorageOptions.Key).Get<StorageOptions>();

        if (storageOptions == null)
        {
            throw new ConfigurationException("StorageOptions with key 'Storage' not configured");
        }

        collection.AddMinio(configureClient => configureClient
            .WithEndpoint(storageOptions.Endpoint, storageOptions.Port)
            .WithCredentials(storageOptions.AccessKey, storageOptions.SecretKey)
            .WithSSL(!isDevelopment)
            .Build());

        collection.AddDbContext<ApplicationDbContext>();
        collection.AddDbContext<ApplicationReadDbContext>();

        return collection;
    }
}