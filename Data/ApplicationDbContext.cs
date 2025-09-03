using Brud_Application.Server.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace Brud_Application.Server.Data
{
    public class ApplicationDbContext : DbContext
    {   
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Users> Users { get; set; }
        public DbSet<Accounts> Accounts { get; set; }

        public DbSet<Products> Products { get; set; }
        public DbSet<ProductSizes> productSizes { get; set; }

        public DbSet<Orders> Orders { get; set; }
        public DbSet<OrderItems> OrderItems { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Accounts>()
                .HasOne(a => a.User)
                .WithMany()
                .HasForeignKey(a => a.User_id);

            modelBuilder.Entity<Products>()
            .Property(p => p.Pro_id)
            .ValueGeneratedOnAdd();

            modelBuilder.Entity<Products>()
            .HasKey(p => p.Pro_id);


            modelBuilder.Entity<ProductSizes>()
                .HasKey(ps => ps.SizeId);

            modelBuilder.Entity<ProductSizes>()
                .Property(ps => ps.SizeId)
                .ValueGeneratedOnAdd();

            // Relationship
            modelBuilder.Entity<Products>()
                .HasMany(p => p.Sizes)
                .WithOne(ps => ps.product)
                .HasForeignKey(ps => ps.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OrderItems>(entity =>
            {
                entity.HasKey(oi => oi.Id);
                entity.Property(oi => oi.Id).ValueGeneratedOnAdd();

                // Relationship with Orders
                entity.HasOne(oi => oi.Order)
                      .WithMany(o => o.OrderItems)
                      .HasForeignKey(oi => oi.OrderId)
                      .OnDelete(DeleteBehavior.Cascade);

                // Configure decimal precision for Price
                entity.Property(oi => oi.price)
                      .HasColumnType("decimal(18,2)");
            });

            // Configure Orders entity
            modelBuilder.Entity<Orders>(entity =>
            {
                entity.HasKey(o => o.OrderId);
                entity.Property(o => o.OrderId).ValueGeneratedOnAdd();

                // Relationship with Users
                entity.HasOne(o => o.User)
                      .WithMany(u => u.Orders)
                      .HasForeignKey(o => o.UserId)
                      .OnDelete(DeleteBehavior.Cascade);

                // Configure decimal precision for TotalPrice
                entity.Property(o => o.TotalPrice)
                      .HasColumnType("decimal(18,2)");

                // Configure OrderStatus with max length
                entity.Property(o => o.OrderStatus)
                      .HasMaxLength(50)
                      .IsRequired(false); // Or .IsRequired() if you want it required
            });

        }
    }
}