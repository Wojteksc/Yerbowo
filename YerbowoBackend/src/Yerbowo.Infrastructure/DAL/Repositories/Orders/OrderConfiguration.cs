namespace Yerbowo.Infrastructure.DAL.Repositories.Orders;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.OwnsOne(x => x.TotalCost, money =>
        {
            money.Property(m => m.Value)
                .HasColumnName("TotalCost")
                .HasColumnType("decimal(16,2)")
                .IsRequired();
            money.Property(m => m.Currency)
                .HasColumnName("TotalCostCurrency")
                .HasMaxLength(3)
                .IsRequired();
        });

        builder.HasMany(o => o.OrderItems)
            .WithOne(oi => oi.Order)
            .IsRequired();

        builder.HasOne(o => o.Address);

        builder.HasOne(o => o.User)
            .WithMany()
            .OnDelete(DeleteBehavior.NoAction);
    }
}