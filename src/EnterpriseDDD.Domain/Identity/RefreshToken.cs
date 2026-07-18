using EnterpriseDDD.Domain.Common;

namespace EnterpriseDDD.Domain.Identity;

public sealed class RefreshToken : AuditableEntity
{
    public Guid Id { get; set; }

    public string Token { get; set; } = string.Empty;

    public string UserId { get; set; } = string.Empty;

    public DateTimeOffset ExpiresOnUtc { get; set; }
}
