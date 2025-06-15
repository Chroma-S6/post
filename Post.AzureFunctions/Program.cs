using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Minio;

var builder = FunctionsApplication.CreateBuilder(args);

builder.ConfigureFunctionsWebApplication();

builder.Services
    .AddApplicationInsightsTelemetryWorkerService()
    .ConfigureFunctionsApplicationInsights();

var minioAccessKey = builder.Configuration["Minio:AccessKey"] ?? throw new ApplicationException("No AccessKey");
var minioSecretKey = builder.Configuration["Minio:SecretKey"] ?? throw new ApplicationException("No SecretKey");

builder.Services.AddMinio(configureClient => configureClient
    .WithEndpoint("objects.melanievandegraaf.nl", 443)
    .WithCredentials(minioAccessKey, minioSecretKey)
    .Build());

var host = builder.Build();

host.Run();