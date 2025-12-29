    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using BE.Models;

    namespace BE.Configuration
    {
        public class SupplierConfiguration : IEntityTypeConfiguration<Supplier>
        {
            public void Configure(EntityTypeBuilder<Supplier> builder)
            {
                // PK
                builder.HasKey(x => x.SupplierId);

                // Name
                builder.Property(x => x.SupplierName)
                       .IsRequired()
                       .HasMaxLength(100);

                // Email
                builder.Property(x => x.Email)
                       .HasMaxLength(100);

                // Phone
                builder.Property(x => x.Phone)
                       .HasMaxLength(20);

                // Status
                builder.Property(x => x.Status)
                       .HasDefaultValue("active");

                // Dates
                builder.Property(x => x.CreatedAt)
                       .HasDefaultValueSql("GETDATE()");

                builder.Property(x => x.UpdatedAt)
                       .HasDefaultValueSql("GETDATE()");

                // CHECK constraint
                builder.ToTable(t =>
                {
                    t.HasCheckConstraint(
                        "CK_Supplier_Status",
                        "Status IN ('active','inactive')"
                    );
                });
            }
        }
    }
