using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using BE.Models;

namespace BE.Configuration
{
    public class InvoiceDetailConfiguration : IEntityTypeConfiguration<InvoiceDetail>
    {
        public void Configure(EntityTypeBuilder<InvoiceDetail> builder)
        {
            // PK
            builder.HasKey(x => x.InvoiceDetailId);

            // Quantity
            builder.Property(x => x.Quantity)
                   .IsRequired();

            // Decimal
            builder.Property(x => x.UnitPrice)
                   .HasColumnType("decimal(18,2)")
                   .IsRequired();

            // CreatedAt
            builder.Property(x => x.CreatedAt)
                   .HasDefaultValueSql("GETDATE()");

            // FK -> Invoice
            builder.HasOne(x => x.Invoice)
                   .WithMany(x => x.InvoiceDetails)
                   .HasForeignKey(x => x.InvoiceId)
                   .OnDelete(DeleteBehavior.Cascade);

            // FK -> Product
            builder.HasOne(x => x.Product)
                   .WithMany(x => x.InvoiceDetails)
                   .HasForeignKey(x => x.ProductId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Unique (Invoice + Product)
            builder.HasIndex(x => new { x.InvoiceId, x.ProductId })
                   .IsUnique();
        }
    }
}
