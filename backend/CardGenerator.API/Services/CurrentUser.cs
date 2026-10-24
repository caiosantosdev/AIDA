using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using CardGenerator.Application.Interfaces;
using Microsoft.AspNetCore.Http;

namespace CardGenerator.API.Services;

public class CurrentUser : ICurrentUser
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUser(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public Guid? Id
    {
        get
        {
            var user = _httpContextAccessor.HttpContext?.User;
            var sub = user?.FindFirst(JwtRegisteredClaimNames.Sub)?.Value 
                   ?? user?.FindFirst("sub")?.Value 
                   ?? user?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            return Guid.TryParse(sub, out var id) ? id : null;
        }
    }

    public string? Email
    {
        get
        {
            var user = _httpContextAccessor.HttpContext?.User;
            return user?.FindFirst(JwtRegisteredClaimNames.Email)?.Value 
                ?? user?.FindFirst("email")?.Value 
                ?? user?.FindFirst(ClaimTypes.Email)?.Value;
        }
    }

    public bool IsAuthenticated => _httpContextAccessor.HttpContext?.User?.Identity?.IsAuthenticated ?? false;
}

