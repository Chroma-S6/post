using System.Runtime.CompilerServices;
using Common;
using Common.Authentication;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Post.Contract;
using Post.Data.Consumers;
using Post.Data.DbContext;
using Post.Data.Extensions;
using Post.UseCases.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<PostCreatedConsumer>();
    x.UsingRabbitMq((context, cfg) =>
    {
        // transport, middleware, other configuration

        cfg.ConfigureEndpoints(context);
    });
});
builder.Services.AddSwaggerGen();
builder.Services.AddIdentityServices(builder.Environment.IsDevelopment());
builder.Services
    .AddData(builder.Configuration, builder.Environment.IsDevelopment())
    .AddLogic();
builder.Services.AddAutoMapper(typeof(Program), typeof(Post.Data.Extensions.IServiceCollectionExtension),
    typeof(Post.UseCases.Extensions.IServiceCollectionExtension));
var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await db.Database.MigrateAsync();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.MapControllers();

app.Run();