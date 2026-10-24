using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using CardGenerator.API.Services;
using CardGenerator.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Xunit;

namespace CardGenerator.API.Tests;

public class CurrentUserTests
{
    [Fact]
    public void CurrentUser_WhenAuthenticatedWithSubAndEmail_ReturnsIdAndEmail()
    {
        var expectedUserId = Guid.NewGuid();
        const string expectedEmail = "usuario@dominio.com";

        var claims = new[]
        {
            new Claim("sub", expectedUserId.ToString()),
            new Claim("email", expectedEmail)
        };
        var identity = new ClaimsIdentity(claims, "TestAuth");
        var principal = new ClaimsPrincipal(identity);

        var httpContext = new DefaultHttpContext { User = principal };
        var httpContextAccessor = new HttpContextAccessor { HttpContext = httpContext };

        ICurrentUser currentUser = new CurrentUser(httpContextAccessor);

        Assert.True(currentUser.IsAuthenticated);
        Assert.Equal(expectedUserId, currentUser.Id);
        Assert.Equal(expectedEmail, currentUser.Email);
    }

    [Fact]
    public void CurrentUser_WhenAuthenticatedWithMappedClaimTypes_ReturnsIdAndEmail()
    {
        var expectedUserId = Guid.NewGuid();
        const string expectedEmail = "usuario.mapped@dominio.com";

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, expectedUserId.ToString()),
            new Claim(ClaimTypes.Email, expectedEmail)
        };
        var identity = new ClaimsIdentity(claims, "TestAuth");
        var principal = new ClaimsPrincipal(identity);

        var httpContext = new DefaultHttpContext { User = principal };
        var httpContextAccessor = new HttpContextAccessor { HttpContext = httpContext };

        ICurrentUser currentUser = new CurrentUser(httpContextAccessor);

        Assert.True(currentUser.IsAuthenticated);
        Assert.Equal(expectedUserId, currentUser.Id);
        Assert.Equal(expectedEmail, currentUser.Email);
    }

    [Fact]
    public void CurrentUser_WhenNotAuthenticated_ReturnsNullIdAndEmail_AndFalseIsAuthenticated()
    {
        var httpContext = new DefaultHttpContext { User = new ClaimsPrincipal(new ClaimsIdentity()) };
        var httpContextAccessor = new HttpContextAccessor { HttpContext = httpContext };

        ICurrentUser currentUser = new CurrentUser(httpContextAccessor);

        Assert.False(currentUser.IsAuthenticated);
        Assert.Null(currentUser.Id);
        Assert.Null(currentUser.Email);
    }

    [Fact]
    public void CurrentUser_WhenHttpContextIsNull_ReturnsNullIdAndEmail_AndFalseIsAuthenticated()
    {
        var httpContextAccessor = new HttpContextAccessor { HttpContext = null };

        ICurrentUser currentUser = new CurrentUser(httpContextAccessor);

        Assert.False(currentUser.IsAuthenticated);
        Assert.Null(currentUser.Id);
        Assert.Null(currentUser.Email);
    }

    [Fact]
    public void CurrentUser_WhenSubIsNotValidGuid_ReturnsNullId()
    {
        var claims = new[]
        {
            new Claim("sub", "not-a-valid-guid"),
            new Claim("email", "usuario@dominio.com")
        };
        var identity = new ClaimsIdentity(claims, "TestAuth");
        var principal = new ClaimsPrincipal(identity);

        var httpContext = new DefaultHttpContext { User = principal };
        var httpContextAccessor = new HttpContextAccessor { HttpContext = httpContext };

        ICurrentUser currentUser = new CurrentUser(httpContextAccessor);

        Assert.True(currentUser.IsAuthenticated);
        Assert.Null(currentUser.Id);
        Assert.Equal("usuario@dominio.com", currentUser.Email);
    }
}

