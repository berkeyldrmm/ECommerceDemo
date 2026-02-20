using ECommerceDemo.Domain.Entites.Carts;
using ECommerceDemo.Domain.Entites.Users;
using ECommerceDemo.Persistence.SeedData;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerceDemo.Persistence.Configurations.Users;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");
        builder.HasKey(u => u.Id);

        builder.Property(u => u.NameSurname)
            .IsRequired()
            .HasMaxLength(150);

        builder.HasOne(u => u.Cart)
            .WithOne(u => u.User)
            .HasForeignKey<Cart>(c => c.UserId);

        builder.HasMany(u => u.Orders)
            .WithOne(o => o.User)
            .HasForeignKey(o => o.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasData(UserSeed.Users);
    }
}
