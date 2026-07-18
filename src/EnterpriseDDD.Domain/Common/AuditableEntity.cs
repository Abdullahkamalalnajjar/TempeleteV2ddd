namespace EnterpriseDDD.Domain.Common;

public abstract class AuditableEntity
{
    public DateTime CreatedUtc { get; set; }

    public DateTime? LastModifiedUtc { get; set; }
}
