using Microsoft.EntityFrameworkCore;
using api.entities;

namespace api.data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users { get; set; }
    public DbSet<Link> Links { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>()
            .HasMany(u => u.Links)
            .WithOne(l => l.User)
            .HasForeignKey(l => l.UserId);
    }
}