using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using BE.Models;

namespace BE.Configuration
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            // PK
            builder.HasKey(x => x.ProductId);

            // Name
            builder.Property(x => x.ProductName)
                   .IsRequired()
                   .HasMaxLength(200);

            // SKU
            builder.Property(x => x.Sku)
                   .HasMaxLength(50);

            builder.HasIndex(x => x.Sku)
                   .IsUnique();

            // Decimal
            builder.Property(x => x.Price)
                   .HasColumnType("decimal(18,2)")
                   .IsRequired();

            builder.Property(x => x.CostPrice)
                   .HasColumnType("decimal(18,2)");

            // Stock
            builder.Property(x => x.StockQuantity)
                   .HasDefaultValue(0);

            builder.Property(x => x.MinStockLevel)
                   .HasDefaultValue(0);

            // Status
            builder.Property(x => x.Status)
                   .HasDefaultValue("active");

            // Dates
            builder.Property(x => x.CreatedAt)
                   .HasDefaultValueSql("GETDATE()");

            builder.Property(x => x.UpdatedAt)
                   .HasDefaultValueSql("GETDATE()");

            // FK Category
            builder.HasOne(x => x.Category)
                   .WithMany(x => x.Products)
                   .HasForeignKey(x => x.CategoryId)
                   .OnDelete(DeleteBehavior.Restrict);

            // FK Supplier
            builder.HasOne(x => x.Supplier)
                   .WithMany(x => x.Products)
                   .HasForeignKey(x => x.SupplierId)
                   .OnDelete(DeleteBehavior.Restrict);

            // CHECK constraint
            builder.ToTable(t =>
            {
                t.HasCheckConstraint(
                    "CK_Product_Status",
                    "Status IN ('active','inactive','out_of_stock')"
                );
            });
        }
    }
}
