using Microsoft.EntityFrameworkCore;
using EnterpriseDDD.Domain.Identity;

namespace EnterpriseDDD.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<RefreshToken> RefreshTokens { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
