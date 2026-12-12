namespace Yerbowo.Infrastructure.DAL.Repositories.Orders;

public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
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
    }
}