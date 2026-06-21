using AcopiGo.Mobile.Models;
using Microsoft.EntityFrameworkCore;
using System.IO;

namespace AcopiGo.Mobile.Data
{
    public class LocalDbContext : DbContext
    {
        public DbSet<LocalFarmer> Farmers { get; set; }
        public DbSet<LocalField> Fields { get; set; }
        public DbSet<LocalProduct> Products { get; set; }
        public DbSet<LocalTransportUnit> TransportUnits { get; set; }
        public DbSet<LocalAcopioTicket> AcopioTickets { get; set; }
        public DbSet<LocalAcopioDetail> AcopioDetails { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var dbPath = Path.Combine(Microsoft.Maui.Storage.FileSystem.AppDataDirectory, "acopigo_local.db");
            optionsBuilder.UseSqlite($"Filename={dbPath}");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<LocalAcopioDetail>()
                .HasOne<LocalAcopioTicket>()
                .WithMany(t => t.Details)
                .HasForeignKey(d => d.LocalAcopioTicketId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
