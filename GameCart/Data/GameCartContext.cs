
using GameCart.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GameCart.Data;

public class GameCartContext(DbContextOptions<GameCartContext> options)
    : IdentityDbContext<Customer>(options)
{
    // Existing DbSets

    public DbSet<Genre> Genres => Set<Genre>();

    public DbSet<Company> Companies => Set<Company>();

    public DbSet<Platform> Platforms => Set<Platform>();

    public DbSet<GameOperatingSystem> OperatingSystems => Set<GameOperatingSystem>();

    public DbSet<Game> Games => Set<Game>();

    public DbSet<GameProfile> GameProfiles => Set<GameProfile>();

    public DbSet<GamePlatform> GamePlatforms => Set<GamePlatform>();

    public DbSet<SystemRequirement> SystemRequirements => Set<SystemRequirement>();

    public DbSet<WindowsUserRole> WindowsUserRoles => Set<WindowsUserRole>();

    public DbSet<CartItem> CartItems => Set<CartItem>();

    // Fluent API Configuration

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(GameCartContext).Assembly);
    }
}
