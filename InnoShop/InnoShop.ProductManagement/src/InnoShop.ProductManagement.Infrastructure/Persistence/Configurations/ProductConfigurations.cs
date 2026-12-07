using InnoShop.ProductManagement.Domain.ProductAggregate;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InnoShop.ProductManagement.Infrastructure.Persistence.Configurations;

public class ProductConfigurations : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("products");

        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id)
            .ValueGeneratedNever();

        builder.Property(p => p.Title).IsRequired().HasMaxLength(500);
        builder.Property(p => p.Description).HasMaxLength(5000);
        builder.Property(p => p.CreatedAt).IsRequired();
        builder.Property(p => p.UpdatedAt).IsRequired();
        builder.Property(p => p.IsActive).IsRequired();

        builder.Property(p => p.Price)
            .HasConversion(
                price => price.Value,
                value => new Price(value))
            .HasColumnName("price")
            .HasPrecision(18, 2)
            .IsRequired();

        // Specs is stored in the products table. Storage and BatteryHealth use value converters
        // rather than nested complex types: EF cannot pass nested complex values to Specs' constructor.
        builder.ComplexProperty(p => p.Specs, specs =>
        {
            specs.Property(s => s.Model)
                .HasColumnName("model")
                .HasMaxLength(100)
                .IsRequired();

            specs.Property(s => s.Storage)
                .HasConversion(
                    storage => storage.Capacity,
                    value => new StorageCapacity(value))
                .HasColumnName("storage_gb")
                .IsRequired();

            specs.Property(s => s.Color)
                .HasColumnName("color")
                .HasMaxLength(50)
                .IsRequired();

            specs.Property(s => s.Condition)
                .HasConversion<string>()
                .HasColumnName("condition")
                .HasMaxLength(20)
                .IsRequired();

            specs.Property(s => s.BatteryHealth)
                .HasConversion(
                    batteryHealth => batteryHealth.Percent,
                    value => new BatteryHealth(value))
                .HasColumnName("battery_health")
                .IsRequired();
        });

        builder.OwnsMany(p => p.Images, image =>
        {
            image.ToTable("product_images");

            image.WithOwner().HasForeignKey("product_id");

            image.Property(i => i.Url)
                 .HasColumnName("url")
                 .HasMaxLength(2048)
                 .IsRequired();

            image.HasKey("product_id", "Url");
        });
        builder.Navigation(p => p.Images)
               .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasQueryFilter(p => p.IsActive);
    }
}
