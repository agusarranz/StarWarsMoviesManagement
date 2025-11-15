using Microsoft.EntityFrameworkCore;
using StarWarsMoviesManagement.Domain.Entities;

namespace StarWarsMoviesManagement.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Movie> Movies { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Username).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(200);
                entity.Property(e => e.PasswordHash).IsRequired();
                entity.Property(e => e.Role).IsRequired().HasMaxLength(50);
                entity.Property(e => e.CreatedAt).IsRequired();
                entity.HasIndex(e => e.Username).IsUnique();
                entity.HasIndex(e => e.Email).IsUnique();
            });

            modelBuilder.Entity<Movie>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Title).IsRequired().HasMaxLength(500);
                entity.Property(e => e.Director).IsRequired().HasMaxLength(500);
                entity.Property(e => e.Producer).IsRequired().HasMaxLength(500);
                entity.Property(e => e.ReleaseDate).IsRequired().HasMaxLength(50);
                entity.Property(e => e.OpeningCrawl).IsRequired();
                entity.Property(e => e.IsFromSwapi).IsRequired();
                entity.Property(e => e.CreatedAt).IsRequired();
            });
        }
    }
}