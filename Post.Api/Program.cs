using Common.Authentication;
using Microsoft.EntityFrameworkCore;
using OpenTelemetry.Metrics;
using Post.Data.DbContext;
using Post.Data.Extensions;
using Post.Data.Mappings;
using Post.UseCases.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddIdentityServices(builder.Configuration, builder.Environment.IsDevelopment());
builder.Services.AddAutoMapper(options =>
{
    options.AddProfile<PostMapping>();
    options.AddProfile<Post.UseCases.Mappings.PostMapping>();
});
builder.Services
    .AddData(builder.Configuration, builder.Environment.IsDevelopment())
    .AddLogic();

builder.Services.AddOpenTelemetry()
    .WithMetrics(mBuilder =>
    {
        mBuilder.AddPrometheusExporter();

        mBuilder.AddMeter("Microsoft.AspNetCore.Hosting",
            "Microsoft.AspNetCore.Server.Kestrel");
        mBuilder.AddView("http.server.request.duration",
            new ExplicitBucketHistogramConfiguration
            {
                Boundaries = new[]
                {
                    0, 0.005, 0.01, 0.025, 0.05,
                    0.075, 0.1, 0.25, 0.5, 0.75, 1, 2.5, 5, 7.5, 10
                }
            });
    });

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await db.Database.MigrateAsync();
}

app.MapPrometheusScrapingEndpoint();

app.UseAuthentication();
app.UseAuthorization();

app.UseSwagger();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
    app.UseSwaggerUI();
else
    app.UseHttpsRedirection();

app.MapControllers();

app.Run();