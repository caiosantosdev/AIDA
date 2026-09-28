namespace CardGenerator.Domain.Common;

public abstract class AuditableEntity : Entity
{
    public DateTime UpdatedAt { get; protected set; }

    protected AuditableEntity() : base()
    {
        UpdatedAt = DateTime.UtcNow;
    }

    protected AuditableEntity(Guid id) : base(id)
    {
        UpdatedAt = DateTime.UtcNow;
    }

    public void Touch()
    {
        UpdatedAt = DateTime.UtcNow;
    }
}
