using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using BE.Models;

namespace BE.Configuration
{
    public class InvoiceConfiguration : IEntityTypeConfiguration<Invoice>
    {
        public void Configure(EntityTypeBuilder<Invoice> builder)
        {
            // PK
            builder.HasKey(x => x.InvoiceId);

            // InvoiceCode
            builder.Property(x => x.InvoiceCode)
                   .IsRequired()
                   .HasMaxLength(50);

            // Decimal
            builder.Property(x => x.TotalAmount)
                   .HasColumnType("decimal(18,2)");

            // Default values
            builder.Property(x => x.PaymentStatus)
                   .HasDefaultValue("unpaid");

            builder.Property(x => x.OrderStatus)
                   .HasDefaultValue("pending");

            builder.Property(x => x.CreatedAt)
                   .HasDefaultValueSql("GETDATE()");

            builder.Property(x => x.UpdatedAt)
                   .HasDefaultValueSql("GETDATE()");

            // CHECK giống SQL
            builder.ToTable(t =>
            {
                t.HasCheckConstraint(
                    "CK_Invoice_PaymentStatus",
                    "PaymentStatus IN ('unpaid','paid','refunded')"
                );

                t.HasCheckConstraint(
                    "CK_Invoice_OrderStatus",
                    "OrderStatus IN ('pending','confirmed','shipping','completed','cancelled')"
                );
            });

            // FK User
            builder.HasOne(x => x.User)
                   .WithMany(x => x.Invoices)
                   .HasForeignKey(x => x.UserId);

            // Invoice -> InvoiceDetail
            builder.HasMany(x => x.InvoiceDetails)
                   .WithOne(x => x.Invoice)
                   .HasForeignKey(x => x.InvoiceId);
        }
    }
}
