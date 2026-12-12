namespace Yerbowo.Infrastructure.DAL.Repositories.Products;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.OwnsOne(x => x.Price, money =>
        {
            money.Property(m => m.Value)
                .HasColumnName("Price")
                .HasColumnType("decimal(16,2)")
                .IsRequired();
            money.Property(m => m.Currency)
                .HasColumnName("PriceCurrency")
                .HasMaxLength(3)
                .IsRequired();
        });

        builder.OwnsOne(x => x.OldPrice, money =>
        {
            money.Property(m => m.Value)
                .HasColumnName("OldPrice")
                .HasColumnType("decimal(16,2)")
                .IsRequired();
            money.Property(m => m.Currency)
                .HasColumnName("OldPriceCurrency")
                .HasMaxLength(3)
                .IsRequired();
        });

        builder.HasOne(p => p.Subcategory)
            .WithMany(c => c.Products)
            .IsRequired();

        builder.Property(x => x.Id).IsRequired().ValueGeneratedOnAdd();
    }
}