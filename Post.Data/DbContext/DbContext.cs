using Common;
using Microsoft.EntityFrameworkCore;
using Post.Data.Dbo;
using Microsoft.Extensions.Options;
using Post.Data.Extensions;

namespace Post.Data.DbContext;
public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, IOptions<PostgresOptions> settings)
    : Microsoft.EntityFrameworkCore.DbContext(options)
{
    public DbSet<PostDbo> Posts { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PostDbo>(builder =>
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.TextContent).HasMaxLength(2200);
            builder.Property(e => e.Tags).HasMaxLength(30);
        });
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder
            .UseNpgsql(
                $"Host={settings.Value.Host};Port={settings.Value.Port};Database={settings.Value.DatabaseName};Username={settings.Value.Username};Password={settings.Value.Password};");
    }
}