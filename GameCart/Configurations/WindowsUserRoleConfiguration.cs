
using GameCart.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GameCart.Data.Configurations;

public class WindowsUserRoleConfiguration
    : IEntityTypeConfiguration<WindowsUserRole>
{
    public void Configure(EntityTypeBuilder<WindowsUserRole> builder)
    {
        builder.ToTable("WindowsUserRoles", table =>
        {
            table.HasCheckConstraint(
                "CK_WindowsUserRoles_Role",
                "[Role] IN ('Admin', 'Customer')");
        });

        // Primary Key
        builder.HasKey(x => x.Id);

        // Windows Username
        builder.Property(x => x.WindowsUsername)
            .IsRequired()
            .HasMaxLength(256);

        // Role
        builder.Property(x => x.Role)
            .IsRequired()
            .HasMaxLength(50);

        // IsActive
        builder.Property(x => x.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        // One mapping per Windows account
        builder.HasIndex(x => x.WindowsUsername)
            .IsUnique();
    }
}
