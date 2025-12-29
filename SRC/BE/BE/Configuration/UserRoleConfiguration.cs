using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using BE.Models;

namespace BE.Configuration
{
    public class UserRoleConfiguration : IEntityTypeConfiguration<UserRole>
    {
        public void Configure(EntityTypeBuilder<UserRole> builder)
        {
            // PK
            builder.HasKey(x => x.RoleId);

            // Role name
            builder.Property(x => x.RoleName)
                   .IsRequired()
                   .HasMaxLength(50);

            builder.HasIndex(x => x.RoleName)
                   .IsUnique();

            // CreatedAt
            builder.Property(x => x.CreatedAt)
                   .HasDefaultValueSql("GETDATE()");
        }
    }
}
