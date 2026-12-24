
using GameCart.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GameCart.Configurations;

public class GameOperatingSystemConfiguration
    : IEntityTypeConfiguration<GameOperatingSystem>
{
    public void Configure(EntityTypeBuilder<GameOperatingSystem> builder)
    {
        builder.HasKey(os => os.Id);

        builder.Property(os => os.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasMany(os => os.SystemRequirements)
            .WithOne(sr => sr.OperatingSystem)
            .HasForeignKey(sr => sr.OperatingSystemId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
