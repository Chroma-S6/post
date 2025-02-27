using Microsoft.EntityFrameworkCore;
using Post.Data.Dbo;
using Microsoft.Extensions.Options;
using Post.Api.Extensions;

namespace Post.Data.DbContext;
public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : Microsoft.EntityFrameworkCore.DbContext(options)
{
    public DbSet<PostDbo> Posts { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PostDbo>(builder =>
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.TextContent).HasMaxLength(255);
            builder.HasOne<PostDbo>(e => e.OwnerUserId).WithMany().HasForeignKey(e => e.OwnerUserId);
        });
    }
}