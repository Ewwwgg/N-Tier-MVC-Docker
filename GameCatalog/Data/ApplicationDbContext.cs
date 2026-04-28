using GameCatalog.Models;
using Microsoft.EntityFrameworkCore;

namespace GameCatalog.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Studio> Studios { get; set; }
        public DbSet<Game> Games { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Studio>().HasData(
                new Studio { Id = 1, Name = "Valve" },
                new Studio { Id = 2, Name = "Facepunch" }
            );

            modelBuilder.Entity<Game>().HasData(
                new Game { Id = 1, Title = "Half-Life 2", StudioId = 1 },
                new Game { Id = 2, Title = "Portal", StudioId = 1 },
                new Game { Id = 3, Title = "Rust", StudioId = 2 }
            );
        }
    }
}
