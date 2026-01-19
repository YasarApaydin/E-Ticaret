using E_Ticaret.Infrastructure.Abstractions;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace E_Ticaret.Persistence.Services;
internal sealed class CurrentUserService : ICurrentUserService
{



    private readonly IHttpContextAccessor _httpContextAccessor;


    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }



    public Guid UserId{
        get{
            var userId = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            return string.IsNullOrEmpty(userId) ? Guid.Empty : Guid.Parse(userId);}}

    public bool IsAuthenticated => _httpContextAccessor.HttpContext?.User?.Identity?.IsAuthenticated ?? false;


    public bool IsAdmin => _httpContextAccessor.HttpContext?.User?.IsInRole("Admin") == true || _httpContextAccessor.HttpContext?.User?.IsInRole("SuperAdmin") == true;
}
