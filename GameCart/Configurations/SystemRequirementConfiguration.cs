using GameCart.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GameCart.Configurations;

public class SystemRequirementConfiguration
    : IEntityTypeConfiguration<SystemRequirement>
{
    public void Configure(EntityTypeBuilder<SystemRequirement> builder)
    {
        builder.HasKey(sr => sr.Id);

        builder.Property(sr => sr.Processor)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(sr => sr.Graphics)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(sr => sr.MemoryGB)
            .IsRequired();

        builder.Property(sr => sr.StorageGB)
            .IsRequired();

        builder.Property(sr => sr.Level)
            .IsRequired()
            .HasConversion<int>();

        builder.HasOne(sr => sr.Game)
            .WithMany(g => g.SystemRequirements)
            .HasForeignKey(sr => sr.GameId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(sr => sr.OperatingSystem)
            .WithMany(os => os.SystemRequirements)
            .HasForeignKey(sr => sr.OperatingSystemId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}