using Microsoft.EntityFrameworkCore;
using Wirehouse2B.Domain;
using Wirehouse2B.Domain.Entities;
namespace Wirehouse2B.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options): base(options) { }
        public DbSet<Warehouse> Warehouses { get; set; }
        public DbSet<Picking> Pickings { get; set; }

        public DbSet<Transfer> Transfers { get; set; }
        public DbSet<Item> Items { get; set; }

        public DbSet<Box> Boxes { get; set; }

        public DbSet<Lot> Lots { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Box>()
                .HasOne(b => b.Lot)
                .WithMany(l => l.Boxes)
                .HasForeignKey(b => b.LotId);
            modelBuilder.Entity<Box>()
                .HasOne(b => b.transfer)
                .WithMany(t => t.Boxes)
                .HasForeignKey(b => b.transferId);
            modelBuilder.Entity<Picking>()
                .HasOne(p => p.Transfer)
                .WithOne(t => t.picking)
                .HasForeignKey<Transfer>(t => t.pickingId);
            modelBuilder.Entity<Picking>()
                .Property(p => p.status)
                .HasConversion<string>();
            modelBuilder.Entity<Transfer>()
            .Property(t => t.status)
            .HasConversion<string>();
            base.OnModelCreating(modelBuilder);
        }
    }
}
