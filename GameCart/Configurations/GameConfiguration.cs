
using GameCart.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GameCart.Configurations;

public class GameConfiguration : IEntityTypeConfiguration<Game>
{
    public void Configure(EntityTypeBuilder<Game> builder)
    {
        builder.HasKey(g => g.Id);

        builder.Property(g => g.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(g => g.ReleaseDate)
            .IsRequired();

        builder.Property(g => g.CreatedAt)
            .IsRequired();

        builder.Property(g => g.UpdatedAt);

        // Game - Genre (Many-to-One)
        builder.HasOne(g => g.Genre)
            .WithMany(genre => genre.Games)
            .HasForeignKey(g => g.GenreId)
            .OnDelete(DeleteBehavior.Restrict);

        // Game - Developer (Many-to-One)
        builder.HasOne(g => g.Developer)
            .WithMany(company => company.DevelopedGames)
            .HasForeignKey(g => g.DeveloperId)
            .OnDelete(DeleteBehavior.Restrict);

        // Game - Publisher (Many-to-One)
        builder.HasOne(g => g.Publisher)
            .WithMany(company => company.PublishedGames)
            .HasForeignKey(g => g.PublisherId)
            .OnDelete(DeleteBehavior.Restrict);

        // Game - GameProfile (One-to-One)
        builder.HasOne(g => g.Profile)
            .WithOne(profile => profile.Game)
            .HasForeignKey<GameProfile>(profile => profile.GameId)
            .OnDelete(DeleteBehavior.Cascade);

        // Game - GamePlatform (One-to-Many)
        builder.HasMany(g => g.GamePlatforms)
            .WithOne(gp => gp.Game)
            .HasForeignKey(gp => gp.GameId)
            .OnDelete(DeleteBehavior.Cascade);

        // Game - SystemRequirement (One-to-Many)
        builder.HasMany(g => g.SystemRequirements)
            .WithOne(sr => sr.Game)
            .HasForeignKey(sr => sr.GameId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
