
using GameCart.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GameCart.Configurations;

public class GameProfileConfiguration
    : IEntityTypeConfiguration<GameProfile>
{
    public void Configure(EntityTypeBuilder<GameProfile> builder)
    {
        builder.HasKey(gp => gp.GameId);

        builder.Property(gp => gp.LogoUrl)
            .IsRequired(false);

        builder.Property(gp => gp.ShortDescription)
            .IsRequired()
            .HasMaxLength(250);

        builder.Property(gp => gp.Description)
            .HasMaxLength(2000);

        builder.Property(gp => gp.Price)
            .HasPrecision(10, 2);
    }
}
