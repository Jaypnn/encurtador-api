using Microsoft.EntityFrameworkCore;
using api.Domain.Entities;

namespace api.Infrastructure.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users { get; set; }
    public DbSet<Link> Links { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(e =>
        {
           // Configuração da tabela Users
           e.ToTable("Users");
           e.HasKey(u => u.UserId);

           // Propriedades com restrições
           e.Property(u => u.Email)
                .HasMaxLength(120)
                .IsRequired();

           e.Property(u => u.Username)
                .HasMaxLength(80)
                .IsRequired();

           e.Property(u => u.PasswordHash)
                .IsRequired();

           // Index para garantir unicidade de email e username
           e.HasIndex(u => u.Email).IsUnique();
           e.HasIndex(u => u.Username).IsUnique();

           // Relação um-para-muitos com Links
           e.HasMany(u => u.Links)
            .WithOne(l => l.User)
            .HasForeignKey(l => l.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Link>(e =>
        {
            // Modelagem da tabela Links
            e.ToTable("Links");
            e.HasKey(l => l.LinkId);;

            // Propriedades com restrições
            e.Property(l => l.FullLink)
                .HasMaxLength(2048)
                .IsRequired();

            e.Property(l => l.ShortLink)
                .HasMaxLength(20)
                .IsRequired();

            // Index para garantir unicidade do short link gerado
            e.HasIndex(l => l.ShortLink)
                .IsUnique();
        });

    }
}