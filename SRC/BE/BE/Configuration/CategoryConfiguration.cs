using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using BE.Models;

namespace BE.Configuration
{
    public class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            // PK
            builder.HasKey(x => x.CategoryId);

            // Name
            builder.Property(x => x.CategoryName)
                   .IsRequired()
                   .HasMaxLength(100);

            // Status
            builder.Property(x => x.Status)
                   .HasDefaultValue("active");

            // Dates
            builder.Property(x => x.CreatedAt)
                   .HasDefaultValueSql("GETDATE()");

            builder.Property(x => x.UpdatedAt)
                   .HasDefaultValueSql("GETDATE()");

            // Self reference (Parent - Children)
            builder.HasOne(x => x.ParentCategory)
                   .WithMany(x => x.Children)
                   .HasForeignKey(x => x.ParentCategoryId)
                   .OnDelete(DeleteBehavior.Restrict);

            // CHECK constraint
            builder.ToTable(t =>
            {
                t.HasCheckConstraint(
                    "CK_Category_Status",
                    "Status IN ('active','inactive')"
                );
            });
        }
    }
}
