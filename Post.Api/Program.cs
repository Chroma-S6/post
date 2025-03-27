using System.ComponentModel.DataAnnotations;
using Common.Authentication;
using Microsoft.EntityFrameworkCore;
using Post.Data.DbContext;
using Post.Data.Extensions;
using Post.UseCases.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddIdentityServices(builder.Configuration, builder.Environment.IsDevelopment());
builder.Services.AddAutoMapper(typeof(Program), typeof(Post.Data.Extensions.IServiceCollectionExtension),
    typeof(Post.UseCases.Extensions.IServiceCollectionExtension));
builder.Services
    .AddData(builder.Configuration, builder.Environment.IsDevelopment())
    .AddLogic();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await db.Database.MigrateAsync();
}

app.UseAuthentication();
app.UseAuthorization();

app.UseSwagger();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwaggerUI();
}
else
{
    app.UseHttpsRedirection();
}

app.MapControllers();

app.Run();