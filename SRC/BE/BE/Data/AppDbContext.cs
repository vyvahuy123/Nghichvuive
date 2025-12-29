using Microsoft.EntityFrameworkCore;
using BE.Models;
using BE.SeedData;

namespace BE.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users => Set<User>();
        public DbSet<UserRole> UserRoles => Set<UserRole>();
        public DbSet<Supplier> Suppliers => Set<Supplier>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<Invoice> Invoices => Set<Invoice>();
        public DbSet<InvoiceDetail> InvoiceDetails => Set<InvoiceDetail>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            ConfigureUserRole(modelBuilder);
            ConfigureUser(modelBuilder);
            ConfigureSupplier(modelBuilder);
            ConfigureCategory(modelBuilder);
            ConfigureProduct(modelBuilder);
            ConfigureInvoice(modelBuilder);
            ConfigureInvoiceDetail(modelBuilder);
            modelBuilder.Seed();
        }

        // ================== CONFIGURATION ==================

        private void ConfigureUserRole(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<UserRole>(entity =>
            {
                entity.ToTable("UserRole");

                entity.HasKey(e => e.RoleId);

                entity.Property(e => e.RoleName)
                      .HasMaxLength(50)
                      .IsRequired();

                entity.HasIndex(e => e.RoleName).IsUnique();

                entity.Property(e => e.CreatedAt)
                      .HasDefaultValueSql("GETDATE()");
            });
        }

        private void ConfigureUser(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("User");

                entity.HasKey(e => e.UserId);

                entity.Property(e => e.Username)
                      .HasMaxLength(50)
                      .IsRequired();

                entity.Property(e => e.Email)
                      .HasMaxLength(100)
                      .IsRequired();

                entity.HasIndex(e => e.Username).IsUnique();
                entity.HasIndex(e => e.Email).IsUnique();
                entity.HasIndex(e => e.RoleId);

                entity.Property(e => e.PasswordHash)
                      .HasMaxLength(255)
                      .IsRequired();

                entity.Property(e => e.Status)
                      .HasMaxLength(20)
                      .HasDefaultValue("active");

                entity.Property(e => e.CreatedAt)
                      .HasDefaultValueSql("GETDATE()");

                entity.Property(e => e.UpdatedAt)
                      .HasDefaultValueSql("GETDATE()");

                entity.HasOne(e => e.Role)
                      .WithMany(r => r.Users)
                      .HasForeignKey(e => e.RoleId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.ToTable(t =>
                {
                    t.HasCheckConstraint(
                        "CK_User_Status",
                        "Status IN ('active','inactive','suspended')");
                });
            });
        }

        private void ConfigureSupplier(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Supplier>(entity =>
            {
                entity.ToTable("Supplier");

                entity.HasKey(e => e.SupplierId);

                entity.Property(e => e.SupplierName)
                      .HasMaxLength(100)
                      .IsRequired();

                entity.Property(e => e.Status)
                      .HasMaxLength(20)
                      .HasDefaultValue("active");

                entity.Property(e => e.CreatedAt)
                      .HasDefaultValueSql("GETDATE()");

                entity.Property(e => e.UpdatedAt)
                      .HasDefaultValueSql("GETDATE()");

                entity.ToTable(t =>
                {
                    t.HasCheckConstraint(
                        "CK_Supplier_Status",
                        "Status IN ('active','inactive')");
                });
            });
        }

        private void ConfigureCategory(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>(entity =>
            {
                entity.ToTable("Category");

                entity.HasKey(e => e.CategoryId);

                entity.Property(e => e.CategoryName)
                      .HasMaxLength(100)
                      .IsRequired();

                entity.Property(e => e.Status)
                      .HasMaxLength(20)
                      .HasDefaultValue("active");

                entity.HasOne(e => e.ParentCategory)
                      .WithMany(e => e.Children)
                      .HasForeignKey(e => e.ParentCategoryId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.Property(e => e.CreatedAt)
                      .HasDefaultValueSql("GETDATE()");

                entity.Property(e => e.UpdatedAt)
                      .HasDefaultValueSql("GETDATE()");
            });
        }

        private void ConfigureProduct(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>(entity =>
            {
                entity.ToTable("Product");

                entity.HasKey(e => e.ProductId);

                entity.Property(e => e.ProductName)
                      .HasMaxLength(200)
                      .IsRequired();

                entity.Property(e => e.Sku)
                      .HasMaxLength(50);

                entity.HasIndex(e => e.Sku).IsUnique();
                entity.HasIndex(e => e.CategoryId);
                entity.HasIndex(e => e.SupplierId);

                entity.Property(e => e.Price)
                      .HasColumnType("decimal(18,2)");

                entity.Property(e => e.CostPrice)
                      .HasColumnType("decimal(18,2)");

                entity.HasOne(e => e.Category)
                      .WithMany(c => c.Products)
                      .HasForeignKey(e => e.CategoryId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Supplier)
                      .WithMany(s => s.Products)
                      .HasForeignKey(e => e.SupplierId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.Property(e => e.CreatedAt)
                      .HasDefaultValueSql("GETDATE()");

                entity.Property(e => e.UpdatedAt)
                      .HasDefaultValueSql("GETDATE()");

                entity.ToTable(t =>
                {
                    t.HasCheckConstraint(
                        "CK_Product_Status",
                        "Status IN ('active','inactive','out_of_stock')");
                });
            });
        }

        private void ConfigureInvoice(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Invoice>(entity =>
            {
                entity.ToTable("Invoice");

                entity.HasKey(e => e.InvoiceId);

                entity.Property(e => e.InvoiceCode)
                      .HasMaxLength(50)
                      .IsRequired();

                entity.HasIndex(e => e.InvoiceCode).IsUnique();
                entity.HasIndex(e => e.UserId);

                entity.Property(e => e.TotalAmount)
                      .HasColumnType("decimal(18,2)");

                entity.Property(e => e.PaymentStatus)
                      .HasMaxLength(20)
                      .HasDefaultValue("unpaid");

                entity.Property(e => e.OrderStatus)
                      .HasMaxLength(30)
                      .HasDefaultValue("pending");

                entity.Property(e => e.CreatedAt)
                      .HasDefaultValueSql("GETDATE()");

                entity.Property(e => e.UpdatedAt)
                      .HasDefaultValueSql("GETDATE()");

                entity.HasOne(e => e.User)
                      .WithMany(u => u.Invoices)
                      .HasForeignKey(e => e.UserId)
                      .OnDelete(DeleteBehavior.Restrict);
            });
        }

        private void ConfigureInvoiceDetail(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<InvoiceDetail>(entity =>
            {
                entity.ToTable("InvoiceDetail");

                entity.HasKey(e => e.InvoiceDetailId);

                entity.Property(e => e.UnitPrice)
                      .HasColumnType("decimal(18,2)");

                entity.HasIndex(e => new { e.InvoiceId, e.ProductId })
                      .IsUnique();

                entity.HasOne(e => e.Invoice)
                      .WithMany(i => i.InvoiceDetails)
                      .HasForeignKey(e => e.InvoiceId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Product)
                      .WithMany(p => p.InvoiceDetails)
                      .HasForeignKey(e => e.ProductId)
                      .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
