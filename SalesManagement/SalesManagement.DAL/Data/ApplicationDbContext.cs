
using Microsoft.EntityFrameworkCore;
using SalesManagement.Model.Entities;

namespace SalesManagement.DAL.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // DbSets
        public DbSet<Product> Products { get; set; }

        public DbSet<Category> Categories { get; set; }

        public DbSet<Unit> Units { get; set; }

        public DbSet<Customer> Customers { get; set; }

        public DbSet<Sale> Sales { get; set; }

        public DbSet<SaleDetails> SaleDetails { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Customer Configuration
            modelBuilder.Entity<Customer>()
                .Property(c => c.OpeningBalance)
                .HasPrecision(18, 2);

            // Sale - Customer Relationship
            modelBuilder.Entity<Sale>()
                .HasOne<Customer>()
                .WithMany()
                .HasForeignKey(s => s.CustomerId);

            // SaleDetails - Sale Relationship
            modelBuilder.Entity<SaleDetails>()
                .HasOne<Sale>()
                .WithMany()
                .HasForeignKey(sd => sd.SaleId);

            // SaleDetails - Product Relationship
            modelBuilder.Entity<SaleDetails>()
                .HasOne<Product>()
                .WithMany()
                .HasForeignKey(sd => sd.ProductId);

            // Product - Category Relationship
            modelBuilder.Entity<Product>()
                .HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // Product - Unit Relationship
            modelBuilder.Entity<Product>()
                .HasOne(p => p.Unit)
                .WithMany(u => u.Products)
                .HasForeignKey(p => p.UnitId)
                .OnDelete(DeleteBehavior.Restrict);

            // Product Decimal Precision
            modelBuilder.Entity<Product>()
                .Property(p => p.PurchasePrice)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Product>()
                .Property(p => p.SellingPrice)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Product>()
                .Property(p => p.StockQuantity)
                .HasPrecision(18, 2);

            // Sale Decimal Precision
            modelBuilder.Entity<Sale>()
                .Property(s => s.TotalAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Sale>()
                .Property(s => s.Discount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Sale>()
                .Property(s => s.NetAmount)
                .HasPrecision(18, 2);

            // SaleDetails Decimal Precision
            modelBuilder.Entity<SaleDetails>()
                .Property(sd => sd.Quantity)
                .HasPrecision(18, 2);

            modelBuilder.Entity<SaleDetails>()
                .Property(sd => sd.UnitPrice)
                .HasPrecision(18, 2);

            modelBuilder.Entity<SaleDetails>()
                .Property(sd => sd.TotalPrice)
                .HasPrecision(18, 2);
        }
    }
}
