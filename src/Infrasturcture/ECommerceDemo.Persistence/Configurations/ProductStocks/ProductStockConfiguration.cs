using ECommerceDemo.Domain.Entites.ProductStocks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerceDemo.Persistence.Configurations.ProductStocks;

public class ProductStockConfiguration : IEntityTypeConfiguration<ProductStock>
{
    public void Configure(EntityTypeBuilder<ProductStock> builder)
    {
        builder.ToTable("ProductStocks");
        builder.HasKey(ps => ps.Id);

        builder.HasOne(ps => ps.Product)
            .WithMany(p => p.ProductStocks)
            .HasForeignKey(ps => ps.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(ps => ps.Warehouse)
            .WithMany(w => w.ProductStocks)
            .HasForeignKey(ps => ps.WarehouseId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
