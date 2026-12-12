namespace Yerbowo.Infrastructure.DAL.Repositories.Subcategories;

public class SubcategoryConfiguration : IEntityTypeConfiguration<Subcategory>
{
    public void Configure(EntityTypeBuilder<Subcategory> builder)
    {
        builder.HasMany(s => s.Products)
            .WithOne(p => p.Subcategory)
            .IsRequired();
    }
}