using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PurpleAlienCorp.Catalog.Domain;

namespace PurpleAlienCorp.Catalog.Infrastructure.Database.Configurations;

public class ProductEntityTypeConfiguration : IEntityTypeConfiguration<ProductEntity>
{
    public void Configure(EntityTypeBuilder<ProductEntity> builder)
    {
        builder.ToTable(nameof(CatalogDbContext.Products));

        builder.HasKey(e => e.Id);
        
        builder.Property(e => e.Name)
            .HasMaxLength(50);
        
        builder.Property(e => e.ImgUri)
            .HasMaxLength(100);
        
        builder.Property(e => e.Description)
            .HasMaxLength(250);

        builder.Property(e => e.Price)
            .HasPrecision(18, 2);
    }
}