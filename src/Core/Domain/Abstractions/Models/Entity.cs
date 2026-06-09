namespace Domain.Abstractions.Models;

public abstract class Entity : IEntity
{
    public Guid Id { get; protected set; } = default!;

    public DateTime CreatedAt { get; protected set; }

    public DateTime? UpdatedAt { get; protected set; }

    public void SetUpdatedAt()
    {
        UpdatedAt = DateTime.UtcNow;
    }
}
