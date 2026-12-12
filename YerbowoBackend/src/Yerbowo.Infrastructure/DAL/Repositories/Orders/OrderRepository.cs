namespace Yerbowo.Infrastructure.DAL.Repositories.Orders;

public class OrderRepository : DbEntityRepository<Order>, IOrderRepository
{
    public OrderRepository(YerbowoContext db) : base(db)
    {
    }

    public override async Task<Order> GetAsync(Guid id)
    {
        return await _entitiesNotRemoved
            .AsNoTracking()
            .AsSplitQuery()
            .Include(x => x.Address)
            .Include(x => x.OrderItems)
            .SingleOrDefaultAsync(x => x.Id == id);
    }

    public async Task<ICollection<Order>> GetByUserAsync(Guid userId)
    {
        return await _entitiesNotRemoved
            .AsNoTracking()
            .AsSplitQuery()
            .Include(x => x.OrderItems)
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.CreatedAt)
            .ThenByDescending(x => x.Id)
            .ToListAsync();
    }
}