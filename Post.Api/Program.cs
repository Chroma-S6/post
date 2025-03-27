using System.ComponentModel.DataAnnotations;
using Common.Authentication;
using Microsoft.EntityFrameworkCore;
using Post.Data.DbContext;
using Post.Data.Extensions;
using Post.UseCases.Extensions;
using Zitadel.Credentials;
using Zitadel.Extensions;


IServiceCollection AddIdentityServicesNew(IServiceCollection services, IConfiguration config,
    bool isDevelopment)
{
    AuthenticationOptions? authOptions = config.GetSection(AuthenticationOptions.Key).Get<AuthenticationOptions>();

    if (authOptions == null)
    {
        throw new InvalidOperationException("Authentication options are not configured.");
    }

    services.AddAuthentication()
        .AddZitadelIntrospection(options =>
        {
            options.Authority = authOptions.Authority.TrimEnd('/');
            options.JwtProfile = Application.LoadFromJsonString(authOptions.JwtProfile);
            options.DiscoveryPolicy.RequireHttps = false;
        });

    services.AddHttpContextAccessor();
    services.AddTransient<IAuthenticationUtility, AuthenticationUtility>();

    return services.AddAuthorization(options =>
    {
        options.AddPolicy("Admin", policy => policy.RequireAssertion(context =>
        {
            var scopeClaim = context.User.FindFirst(claim => claim.Type == "scope");

            if (scopeClaim == null) return false;

            var scopes = scopeClaim.Value.Split(' ');
            return scopes.Any(s => s.Equals("admin", StringComparison.OrdinalIgnoreCase));
        }));
    });
}

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
AddIdentityServicesNew(builder.Services, builder.Configuration, builder.Environment.IsDevelopment());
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