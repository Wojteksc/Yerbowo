namespace Yerbowo.Domain.Primitives;

public abstract class BaseEntity
{
    public Guid Id { get; protected set; }
    public DateTime? CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public bool IsRemoved { get; private set; }

    public void Remove() => IsRemoved = true;
    public void Restore() => IsRemoved = false;
}