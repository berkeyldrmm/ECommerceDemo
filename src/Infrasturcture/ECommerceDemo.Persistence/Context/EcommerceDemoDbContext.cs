using ECommerceDemo.Domain.Entites.Base;
using ECommerceDemo.Domain.Entites.CartProducts;
using ECommerceDemo.Domain.Entites.Carts;
using ECommerceDemo.Domain.Entites.Categories;
using ECommerceDemo.Domain.Entites.ProductCategories;
using ECommerceDemo.Domain.Entites.Products;
using ECommerceDemo.Domain.Entites.ProductStocks;
using ECommerceDemo.Domain.Entites.Roles;
using ECommerceDemo.Domain.Entites.UserRoles;
using ECommerceDemo.Domain.Entites.Users;
using ECommerceDemo.Domain.Entites.Warehouses;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ECommerceDemo.Persistence.Context;

public class EcommerceDemoDbContext : IdentityDbContext<
    User, 
    Role, 
    Guid,
    IdentityUserClaim<Guid>,
    UserRole,
    IdentityUserLogin<Guid>,
    IdentityRoleClaim<Guid>,
    IdentityUserToken<Guid>
>
{
    public DbSet<Category> Categories { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<ProductCategory> ProductCategories { get; set; }
    public DbSet<ProductStock> ProductStocks { get; set; }
    public DbSet<Warehouse> Warehouses { get; set; }
    public DbSet<Cart> Carts { get; set; }
    public DbSet<CartProduct> CartProducts { get; set; }
    public EcommerceDemoDbContext(DbContextOptions<EcommerceDemoDbContext> options) : base(options)
    {
        
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.ApplyConfigurationsFromAssembly(typeof(AssemblyReference).Assembly);

        builder.Ignore<IdentityUserLogin<Guid>>();
        builder.Ignore<IdentityUserRole<Guid>>();
        builder.Ignore<IdentityUserClaim<Guid>>();
        builder.Ignore<IdentityUserToken<Guid>>();
        builder.Ignore<IdentityRoleClaim<Guid>>();
        builder.Ignore<IdentityRole<Guid>>();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var entries = ChangeTracker.Entries<BaseEntity>();
        foreach (var entry in entries)
        {
            if (entry.State == EntityState.Added)
                entry.Property(e => e.CreatedAt).CurrentValue = DateTime.Now;

            if (entry.State == EntityState.Modified)
                entry.Property(e => e.UpdatedAt).CurrentValue = DateTime.Now;
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}
