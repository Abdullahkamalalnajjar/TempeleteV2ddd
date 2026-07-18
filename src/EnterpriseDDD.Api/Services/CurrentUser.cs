using System.Security.Claims;
using EnterpriseDDD.Application.Common.Interfaces;

namespace EnterpriseDDD.Api.Services;

public sealed class CurrentUser(IHttpContextAccessor httpContextAccessor) : IUser
{
    public string? Id => httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
}
