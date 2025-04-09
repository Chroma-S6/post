using Common;
using Microsoft.EntityFrameworkCore;
using Post.Data.Dbo;
using Microsoft.Extensions.Options;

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
            builder.Property(e => e.TextContent).HasMaxLength(ChromaConstants.MaximumMessageLength);
            builder.Property(e => e.Tags).HasMaxLength(ChromaConstants.MaximumTagsAmount);
        });
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder
            .UseNpgsql(
                $"Host={settings.Value.Host};Port={settings.Value.Port};Database={settings.Value.DatabaseName};Username={settings.Value.Username};Password={settings.Value.Password};");
    }
}