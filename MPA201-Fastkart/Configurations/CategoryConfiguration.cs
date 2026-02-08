using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MPA201_Fastkart.Models;

namespace MPA201_Fastkart.Configurations;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {

    }
}

public class CategoryLanguageConfiguration : IEntityTypeConfiguration<CategoryLanguage>
{
    public void Configure(EntityTypeBuilder<CategoryLanguage> builder)
    {
        builder.Property(cl => cl.Name).IsRequired().HasMaxLength(100);


        builder.HasOne(x => x.Language)
            .WithMany(x => x.CategoryLanguages)
            .HasForeignKey(x => x.LanguageCode)
            .HasPrincipalKey(x => x.Code).OnDelete(DeleteBehavior.Cascade);


        builder.HasOne(x => x.Category)
            .WithMany(x => x.CategoryLanguages)
            .HasForeignKey(x => x.CategoryId)
            .HasPrincipalKey(x => x.Id).OnDelete(DeleteBehavior.Cascade);
    }
}

public class LanguageConfiguration : IEntityTypeConfiguration<Language>
{
    public void Configure(EntityTypeBuilder<Language> builder)
    {

        builder.Property(l => l.Code).IsRequired().HasMaxLength(10);
        builder.Property(l => l.Name).IsRequired().HasMaxLength(100);
    }
}



public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.Property(p => p.Price).HasPrecision(18, 2);
        builder.HasOne(x => x.Category)
            .WithMany(x => x.Products)
            .HasForeignKey(x => x.CategoryId)
            .HasPrincipalKey(x => x.Id).OnDelete(DeleteBehavior.Cascade);
    }
}

public class ProductLanguageConfiguration : IEntityTypeConfiguration<ProductLanguage>
{
    public void Configure(EntityTypeBuilder<ProductLanguage> builder)
    {
        builder.Property(pl => pl.Name).IsRequired().HasMaxLength(200);
        builder.Property(pl => pl.Description).IsRequired().HasMaxLength(1000);


        builder.HasOne(x => x.Language)
            .WithMany(x => x.ProductLanguages)
            .HasForeignKey(x => x.LanguageCode)
            .HasPrincipalKey(x => x.Code).OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Product)
            .WithMany(x => x.ProductLanguages)
            .HasForeignKey(x => x.ProductId)
            .HasPrincipalKey(x => x.Id).OnDelete(DeleteBehavior.Cascade);
    }
}
