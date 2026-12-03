using Microsoft.EntityFrameworkCore;
using TechService.Models;

namespace TechService.Data
{
    public class TechServiceDbContext : DbContext
    {
        private const string ConnectionString =
            @"Server=.\SQLEXPRESS;Database=TechServiceDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public DbSet<Customer> Customers { get; set; } = null!;
        public DbSet<Device> Devices { get; set; } = null!;
        public DbSet<RepairOrder> RepairOrders { get; set; } = null!;
        public DbSet<RepairTask> RepairTasks { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(ConnectionString);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Customer>().ToTable("Customers");
            modelBuilder.Entity<Device>().ToTable("Devices");
            modelBuilder.Entity<RepairOrder>().ToTable("RepairOrders");
            modelBuilder.Entity<RepairTask>().ToTable("RepairTasks");

            modelBuilder.Entity<Device>()
                .HasOne(d => d.Customer)
                .WithMany(c => c.Devices)
                .HasForeignKey(d => d.CustomerId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RepairOrder>()
                .HasOne(o => o.Device)
                .WithMany(d => d.RepairOrders)
                .HasForeignKey(o => o.DeviceId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RepairTask>()
                .HasOne(t => t.RepairOrder)
                .WithMany(o => o.RepairTasks)
                .HasForeignKey(t => t.RepairOrderId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
