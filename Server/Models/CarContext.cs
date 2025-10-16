using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace Server.Models
{
    public class CarContext : DbContext
    {
        public DbSet<Car> Cars { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // Bağlantını özün yaratdığın baza ilə dəyiş
                optionsBuilder.UseSqlServer(@"Data Source=DESKTOP-P2DV77A\SQLEXPRESS;Initial Catalog=CarDB;Integrated Security=True;TrustServerCertificate=True;
");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Car>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Make).HasMaxLength(50);
                entity.Property(e => e.Model).HasMaxLength(50);
                entity.Property(e => e.VIN).HasMaxLength(50);
                entity.Property(e => e.Color).HasMaxLength(30);
            });
        }
    }
}
