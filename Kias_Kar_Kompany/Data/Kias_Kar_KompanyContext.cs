using Microsoft.EntityFrameworkCore;
using Kias_Kar_Kompany.Models;

namespace Kias_Kar_Kompany.Data
{
    public class Kias_Kar_KompanyContext : DbContext
    {
        public Kias_Kar_KompanyContext(DbContextOptions<Kias_Kar_KompanyContext> options)
            : base(options)
        {
        }

        public DbSet<Vehicle> Vehicle { get; set; } = default!;
        public DbSet<Manufacturer> Manufacturer { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Vehicle -> Manufacturer: optional relationship
            modelBuilder.Entity<Vehicle>()
                .HasOne(v => v.Manufacturer)
                .WithMany(m => m.Vehicles)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}