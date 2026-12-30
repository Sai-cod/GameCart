
using GameCart.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GameCart.Data.Configurations;

public class CartItemConfiguration : IEntityTypeConfiguration<CartItem>
{
    public void Configure(EntityTypeBuilder<CartItem> builder)
    {
        builder.ToTable("CartItems");

        builder.HasKey(cartItem => cartItem.Id);

        builder.Property(cartItem => cartItem.CustomerId)
            .IsRequired()
            .HasMaxLength(450);

        builder.Property(cartItem => cartItem.Quantity)
            .IsRequired();

        builder.Property(cartItem => cartItem.AddedAt)
            .IsRequired();

        // One Customer can have multiple CartItems
        builder.HasOne(cartItem => cartItem.Customer)
            .WithMany()
            .HasForeignKey(cartItem => cartItem.CustomerId)
            .OnDelete(DeleteBehavior.Cascade);

        // One Game can appear in multiple Customers' carts
        builder.HasOne(cartItem => cartItem.Game)
            .WithMany()
            .HasForeignKey(cartItem => cartItem.GameId)
            .OnDelete(DeleteBehavior.Restrict);

        // Prevent duplicate games in the same customer's cart
        builder.HasIndex(cartItem => new
        {
            cartItem.CustomerId,
            cartItem.GameId
        })
        .IsUnique();
    }
}
