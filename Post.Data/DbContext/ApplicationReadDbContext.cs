using Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Post.Data.Dbo;

namespace Post.Data.DbContext;

public class ApplicationReadDbContext(
    DbContextOptions<ApplicationReadDbContext> options,
    IOptions<PostgresOptions> settings)
    : Microsoft.EntityFrameworkCore.DbContext(options)
{
    public DbSet<PostDbo> Posts { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PostDbo>(builder =>
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Caption).HasMaxLength(ChromaConstants.MaximumMessageLength);
        });
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder
            .UseNpgsql(
                $"Host={settings.Value.ReadHost ?? settings.Value.Host};Port={settings.Value.ReadPort ?? settings.Value.Port};Database={settings.Value.DatabaseName};Username={settings.Value.Username};Password={settings.Value.Password};")
            .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
    }
}