using ECommerceDemo.Domain.Entites.Warehouses;
using ECommerceDemo.Persistence.SeedData;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerceDemo.Persistence.Configurations.Warehouses;

public class WarehouseConfiguration : IEntityTypeConfiguration<Warehouse>
{
    public void Configure(EntityTypeBuilder<Warehouse> builder)
    {
        builder.ToTable("Warehouses");
        builder.HasKey(w => w.Id);

        builder.Property(w => w.Name)
            .IsRequired()
            .HasMaxLength(100);
        builder.Property(w => w.Location)
            .IsRequired()
            .HasMaxLength(200);
        builder.Property(w => w.MapsUrl)
            .IsRequired()
            .HasMaxLength(1000);

        builder.HasData(WarehouseSeed.Warehouses);
    }
}
