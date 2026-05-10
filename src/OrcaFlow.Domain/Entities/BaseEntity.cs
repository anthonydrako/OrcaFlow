namespace OrcaFlow.Domain.Entities;

public abstract class BaseEntity
{
    public Guid Id { get; protected set; } = Guid.NewGuid();
    public DateTime CreatedAt { get; protected set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; protected set; }
    public bool IsDeleted { get; protected set; } = false;
    public string? CreatedBy { get; protected set; }

    protected void SetUpdated() => UpdatedAt = DateTime.UtcNow;
    public void SoftDelete() => IsDeleted = true;
    public void SetCreatedBy(string userId) => CreatedBy = userId;
}
