using Microsoft.EntityFrameworkCore;
using BureauOrdre.Api.Models;

namespace BureauOrdre.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Courrier> Courriers { get; set; }
        public DbSet<HistoriqueCourrier> HistoriqueCourriers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuration des relations
            modelBuilder.Entity<Courrier>()
                .HasOne(c => c.User)
                .WithMany(u => u.Courriers)
                .HasForeignKey(c => c.UserId);

            modelBuilder.Entity<HistoriqueCourrier>()
                .HasOne(h => h.User)
                .WithMany()
                .HasForeignKey(h => h.UserId);

            modelBuilder.Entity<HistoriqueCourrier>()
                .HasOne(h => h.Courrier)
                .WithMany()
                .HasForeignKey(h => h.CourrierId);
        }
    }
}