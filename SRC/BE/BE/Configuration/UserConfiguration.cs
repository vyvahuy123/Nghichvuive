using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using BE.Models;

namespace BE.Configuration
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            // PK
            builder.HasKey(x => x.UserId);

            // Username
            builder.Property(x => x.Username)
                   .IsRequired()
                   .HasMaxLength(50);

            builder.HasIndex(x => x.Username)
                   .IsUnique();

            // Email
            builder.Property(x => x.Email)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.HasIndex(x => x.Email)
                   .IsUnique();

            // Password
            builder.Property(x => x.PasswordHash)
                   .IsRequired()
                   .HasMaxLength(255);

            // Status
            builder.Property(x => x.Status)
                   .HasDefaultValue("active");

            // Dates
            builder.Property(x => x.CreatedAt)
                   .HasDefaultValueSql("GETDATE()");

            builder.Property(x => x.UpdatedAt)
                   .HasDefaultValueSql("GETDATE()");

            // FK Role
            builder.HasOne(x => x.Role)
                   .WithMany(x => x.Users)
                   .HasForeignKey(x => x.RoleId)
                   .OnDelete(DeleteBehavior.Restrict);

            // CHECK
            builder.ToTable(t =>
            {
                t.HasCheckConstraint(
                    "CK_User_Status",
                    "Status IN ('active','inactive','suspended')"
                );
            });
        }
    }
}
