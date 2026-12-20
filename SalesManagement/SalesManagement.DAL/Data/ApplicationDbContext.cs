
using Microsoft.EntityFrameworkCore;
using SalesManagement.Model.Entities;

namespace SalesManagement.DAL.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // =====================================
        // DbSets - Existing Database Tables
        // =====================================

        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Sale> Sales { get; set; }
        public DbSet<SaleDetails> SaleDetails { get; set; }

        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<Purchase> Purchases { get; set; }
        public DbSet<PurchaseDetail> PurchaseDetails { get; set; }
        public DbSet<PurchasePayment> PurchasePayments { get; set; }

        public DbSet<SalePayment> SalePayments { get; set; }
        public DbSet<SaleReturn> SaleReturns { get; set; }
        public DbSet<SaleReturnDetail> SaleReturnDetails { get; set; }

        public DbSet<CustomerCreditTransaction> CustomerCreditTransactions { get; set; }
        public DbSet<SupplierCreditTransaction> SupplierCreditTransactions { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // =====================================
            // Ignore Entities Not Yet In Database
            // =====================================

            modelBuilder.Ignore<Category>();
            modelBuilder.Ignore<Unit>();


            // =====================================
            // Customer Configuration
            // =====================================

            modelBuilder.Entity<Customer>()
                .Property(c => c.OpeningBalance)
                .HasPrecision(18, 2);


            // =====================================
            // Supplier Configuration
            // =====================================

            modelBuilder.Entity<Supplier>()
                .Property(s => s.OpeningBalance)
                .HasPrecision(18, 2);


            // =====================================
            // Product Configuration
            // =====================================

            modelBuilder.Entity<Product>()
                .Property(p => p.PurchasePrice)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Product>()
                .Property(p => p.SellingPrice)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Product>()
                .Property(p => p.StockQuantity)
                .HasPrecision(18, 2);


            // =====================================
            // Sale Configuration
            // =====================================

            modelBuilder.Entity<Sale>()
                .Property(s => s.TotalAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Sale>()
                .Property(s => s.Discount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Sale>()
                .Property(s => s.NetAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Sale>()
                .Property(s => s.PaidAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Sale>()
                .Property(s => s.CancellationReason)
                .HasMaxLength(500);


            // =====================================
            // SaleDetails Configuration
            // =====================================

            modelBuilder.Entity<SaleDetails>()
                .Property(sd => sd.Quantity)
                .HasPrecision(18, 2);

            modelBuilder.Entity<SaleDetails>()
                .Property(sd => sd.UnitPrice)
                .HasPrecision(18, 2);

            modelBuilder.Entity<SaleDetails>()
                .Property(sd => sd.TotalPrice)
                .HasPrecision(18, 2);


            // =====================================
            // Purchase Configuration
            // =====================================

            modelBuilder.Entity<Purchase>()
                .Property(p => p.TotalAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Purchase>()
                .Property(p => p.Discount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Purchase>()
                .Property(p => p.NetAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Purchase>()
                .Property(p => p.PaidAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Purchase>()
                .Property(p => p.CancellationReason)
                .HasMaxLength(500);


            // =====================================
            // PurchaseDetail Configuration
            // =====================================

            modelBuilder.Entity<PurchaseDetail>()
                .Property(pd => pd.Quantity)
                .HasPrecision(18, 2);

            modelBuilder.Entity<PurchaseDetail>()
                .Property(pd => pd.UnitPrice)
                .HasPrecision(18, 2);

            modelBuilder.Entity<PurchaseDetail>()
                .Property(pd => pd.TotalPrice)
                .HasPrecision(18, 2);


            // =====================================
            // PurchasePayment Configuration
            // =====================================

            modelBuilder.Entity<PurchasePayment>()
                .Property(pp => pp.Amount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<PurchasePayment>()
                .Property(pp => pp.Notes)
                .HasMaxLength(500);


            // =====================================
            // SalePayment Configuration
            // =====================================

            modelBuilder.Entity<SalePayment>()
                .Property(sp => sp.Amount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<SalePayment>()
                .Property(sp => sp.Notes)
                .HasMaxLength(500);


            // =====================================
            // SaleReturn Configuration
            // =====================================

            modelBuilder.Entity<SaleReturn>()
                .Property(sr => sr.TotalReturnAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<SaleReturn>()
                .Property(sr => sr.ReturnReason)
                .HasMaxLength(500);


            // =====================================
            // SaleReturnDetail Configuration
            // =====================================

            modelBuilder.Entity<SaleReturnDetail>()
                .Property(srd => srd.Quantity)
                .HasPrecision(18, 2);

            modelBuilder.Entity<SaleReturnDetail>()
                .Property(srd => srd.UnitPrice)
                .HasPrecision(18, 2);

            modelBuilder.Entity<SaleReturnDetail>()
                .Property(srd => srd.TotalPrice)
                .HasPrecision(18, 2);


            // =====================================
            // CustomerCreditTransaction
            // =====================================

            modelBuilder.Entity<CustomerCreditTransaction>()
                .Property(cct => cct.Amount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<CustomerCreditTransaction>()
                .Property(cct => cct.Description)
                .HasMaxLength(500);


            // =====================================
            // SupplierCreditTransaction
            // =====================================

            modelBuilder.Entity<SupplierCreditTransaction>()
                .Property(sct => sct.Amount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<SupplierCreditTransaction>()
                .Property(sct => sct.Description)
                .HasMaxLength(500);


            // =====================================
            // Foreign Key Relationships
            // =====================================

            // Sales -> Customers (CASCADE)
            modelBuilder.Entity<Sale>()
                .HasOne<Customer>()
                .WithMany()
                .HasForeignKey(s => s.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);


            // SaleDetails -> Sales (CASCADE)
            modelBuilder.Entity<SaleDetails>()
                .HasOne<Sale>()
                .WithMany()
                .HasForeignKey(sd => sd.SaleId)
                .OnDelete(DeleteBehavior.Cascade);


            // SaleDetails -> Products (CASCADE)
            modelBuilder.Entity<SaleDetails>()
                .HasOne<Product>()
                .WithMany()
                .HasForeignKey(sd => sd.ProductId)
                .OnDelete(DeleteBehavior.Cascade);


            // Purchases -> Suppliers (NO ACTION)
            modelBuilder.Entity<Purchase>()
                .HasOne<Supplier>()
                .WithMany()
                .HasForeignKey(p => p.SupplierId)
                .OnDelete(DeleteBehavior.ClientSetNull);


            // PurchaseDetails -> Purchases (NO ACTION)
            modelBuilder.Entity<PurchaseDetail>()
                .HasOne<Purchase>()
                .WithMany()
                .HasForeignKey(pd => pd.PurchaseId)
                .OnDelete(DeleteBehavior.ClientSetNull);


            // PurchaseDetails -> Products (NO ACTION)
            modelBuilder.Entity<PurchaseDetail>()
                .HasOne<Product>()
                .WithMany()
                .HasForeignKey(pd => pd.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull);


            // PurchasePayments -> Purchases (NO ACTION)
            modelBuilder.Entity<PurchasePayment>()
                .HasOne<Purchase>()
                .WithMany()
                .HasForeignKey(pp => pp.PurchaseId)
                .OnDelete(DeleteBehavior.ClientSetNull);


            // SalePayments -> Sales (NO ACTION)
            modelBuilder.Entity<SalePayment>()
                .HasOne<Sale>()
                .WithMany()
                .HasForeignKey(sp => sp.SaleId)
                .OnDelete(DeleteBehavior.ClientSetNull);


            // SaleReturns -> Sales (NO ACTION)
            modelBuilder.Entity<SaleReturn>()
                .HasOne<Sale>()
                .WithMany()
                .HasForeignKey(sr => sr.SaleId)
                .OnDelete(DeleteBehavior.ClientSetNull);


            // SaleReturnDetails -> SaleReturns (NO ACTION)
            modelBuilder.Entity<SaleReturnDetail>()
                .HasOne<SaleReturn>()
                .WithMany()
                .HasForeignKey(srd => srd.SaleReturnId)
                .OnDelete(DeleteBehavior.ClientSetNull);


            // SaleReturnDetails -> SaleDetails (NO ACTION)
            modelBuilder.Entity<SaleReturnDetail>()
                .HasOne<SaleDetails>()
                .WithMany()
                .HasForeignKey(srd => srd.SaleDetailId)
                .OnDelete(DeleteBehavior.ClientSetNull);


            // SaleReturnDetails -> Products (NO ACTION)
            modelBuilder.Entity<SaleReturnDetail>()
                .HasOne<Product>()
                .WithMany()
                .HasForeignKey(srd => srd.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull);


            // CustomerCreditTransactions -> Customers (NO ACTION)
            modelBuilder.Entity<CustomerCreditTransaction>()
                .HasOne<Customer>()
                .WithMany()
                .HasForeignKey(cct => cct.CustomerId)
                .OnDelete(DeleteBehavior.ClientSetNull);


            // CustomerCreditTransactions -> SaleReturns (NO ACTION)
            modelBuilder.Entity<CustomerCreditTransaction>()
                .HasOne<SaleReturn>()
                .WithMany()
                .HasForeignKey(cct => cct.SaleReturnId)
                .OnDelete(DeleteBehavior.ClientSetNull);


            // SupplierCreditTransactions -> Suppliers (NO ACTION)
            modelBuilder.Entity<SupplierCreditTransaction>()
                .HasOne<Supplier>()
                .WithMany()
                .HasForeignKey(sct => sct.SupplierId)
                .OnDelete(DeleteBehavior.ClientSetNull);


            // SupplierCreditTransactions -> Purchases (NO ACTION)
            modelBuilder.Entity<SupplierCreditTransaction>()
                .HasOne<Purchase>()
                .WithMany()
                .HasForeignKey(sct => sct.PurchaseId)
                .OnDelete(DeleteBehavior.ClientSetNull);


            // =====================================
            // Database Default Values
            // =====================================

            // Sale PaidAmount Default Value
            modelBuilder.Entity<Sale>()
                .Property(s => s.PaidAmount)
                .HasDefaultValue(0m);


            // Sale Status Default Value
            modelBuilder.Entity<Sale>()
                .Property(s => s.Status)
                .HasDefaultValue(1);


            // Purchase Status Default Value
            modelBuilder.Entity<Purchase>()
                .Property(p => p.Status)
                .HasDefaultValue(1);


            // Customer Credit Transaction Default
            modelBuilder.Entity<CustomerCreditTransaction>()
                .Property(cct => cct.TransactionType)
                .HasDefaultValue(1);


            // Supplier Credit Transaction Default
            modelBuilder.Entity<SupplierCreditTransaction>()
                .Property(sct => sct.TransactionType)
                .HasDefaultValue(1);
        }
    }
}
    