using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using CardGenerator.Domain.Entities;
using CardGenerator.Domain.Interfaces;
using CardGenerator.Infrastructure.Services;
using Microsoft.IdentityModel.Tokens;
using Xunit;

namespace CardGenerator.API.Tests;

public class AuthRequiredApiTests
{
    private record RegisterResponse(string Email, string Password);
    private record LoginResponse(string AccessToken, string RefreshToken);

    private class ControllableTimeProvider : TimeProvider
    {
        private DateTimeOffset _utcNow;
        public ControllableTimeProvider(DateTimeOffset initial) => _utcNow = initial;
        public override DateTimeOffset GetUtcNow() => _utcNow;
        public void Advance(TimeSpan delta) => _utcNow = _utcNow.Add(delta);
    }

    private static readonly string[] ProtectedRoutes = new[]
    {
        "/api/projects",
        "/api/projects/scopes",
        "/api/chats/00000000-0000-0000-0000-000000000001/tickets",
        "/api/onboarding-questions/00000000-0000-0000-0000-000000000001",
        "/api/cards/context-cards",
        "/api/integrations/trello/connect"
    };

    private async Task<(HttpClient Client, CustomWebApplicationFactory Factory, ControllableTimeProvider TimeProvider, string AccessToken, string RefreshToken)> CreateAuthenticatedClientAsync()
    {
        var fixedTime = new DateTimeOffset(2026, 10, 25, 12, 0, 0, TimeSpan.Zero);
        var timeProvider = new ControllableTimeProvider(fixedTime);

        var factory = new CustomWebApplicationFactory
        {
            TimeProvider = timeProvider
        };
        var client = factory.CreateClient();

        client.DefaultRequestHeaders.Add("X-Registration-Key", "valid-test-key-123");
        var regResponse = await client.PostAsJsonAsync("/api/auth/register", new { email = "auth.tester@tcc.edu.br" });
        var regBody = await regResponse.Content.ReadFromJsonAsync<RegisterResponse>(new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });
        client.DefaultRequestHeaders.Remove("X-Registration-Key");

        var loginResponse = await client.PostAsJsonAsync("/api/auth/login", new
        {
            email = "auth.tester@tcc.edu.br",
            password = regBody!.Password
        });
        var loginBody = await loginResponse.Content.ReadFromJsonAsync<LoginResponse>(new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        return (client, factory, timeProvider, loginBody!.AccessToken, loginBody.RefreshToken);
    }

    [Fact]
    public async Task ProtectedRoutes_WithoutToken_Return401Unauthorized()
    {
        using var factory = new CustomWebApplicationFactory();
        using var client = factory.CreateClient();

        foreach (var route in ProtectedRoutes)
        {
            var response = await client.GetAsync(route);
            Assert.True(
                response.StatusCode == HttpStatusCode.Unauthorized,
                $"Expected 401 Unauthorized for '{route}' without token, but got {response.StatusCode}."
            );
        }
    }

    [Fact]
    public async Task ProtectedRoutes_WithMalformedToken_Return401Unauthorized()
    {
        using var factory = new CustomWebApplicationFactory();
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "this-is-not-a-valid-jwt-token");

        foreach (var route in ProtectedRoutes)
        {
            var response = await client.GetAsync(route);
            Assert.True(
                response.StatusCode == HttpStatusCode.Unauthorized,
                $"Expected 401 Unauthorized for '{route}' with malformed token, but got {response.StatusCode}."
            );
        }
    }

    [Fact]
    public async Task ProtectedRoutes_WithBadlySignedToken_Return401Unauthorized()
    {
        using var factory = new CustomWebApplicationFactory();
        using var client = factory.CreateClient();

        // Token signed with a completely different secret
        var otherKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("a-completely-different-signing-secret-for-bad-token-test!"));
        var handler = new JwtSecurityTokenHandler();
        var token = handler.CreateJwtSecurityToken(
            subject: new ClaimsIdentity(new[]
            {
                new Claim("sub", Guid.NewGuid().ToString()),
                new Claim("email", "hacker@domain.com"),
                new Claim("token_use", "access")
            }),
            signingCredentials: new SigningCredentials(otherKey, SecurityAlgorithms.HmacSha256),
            expires: DateTime.UtcNow.AddMinutes(15)
        );
        var badSignedJwt = handler.WriteToken(token);

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", badSignedJwt);

        foreach (var route in ProtectedRoutes)
        {
            var response = await client.GetAsync(route);
            Assert.True(
                response.StatusCode == HttpStatusCode.Unauthorized,
                $"Expected 401 Unauthorized for '{route}' with badly signed token, but got {response.StatusCode}."
            );
        }
    }

    [Fact]
    public async Task ProtectedRoutes_WithExpiredToken_Return401Unauthorized()
    {
        var (client, factory, timeProvider, accessToken, _) = await CreateAuthenticatedClientAsync();
        using (factory)
        using (client)
        {
            // Advance clock past the 15-minute access token lifetime + 1 second
            timeProvider.Advance(TimeSpan.FromMinutes(15) + TimeSpan.FromSeconds(1));

            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            foreach (var route in ProtectedRoutes)
            {
                var response = await client.GetAsync(route);
                Assert.True(
                    response.StatusCode == HttpStatusCode.Unauthorized,
                    $"Expected 401 Unauthorized for '{route}' with expired token, but got {response.StatusCode}."
                );
            }
        }
    }

    [Fact]
    public async Task ProtectedRoutes_WhenRefreshTokenUsedAsAccessToken_Return401Unauthorized()
    {
        var (client, factory, _, _, refreshToken) = await CreateAuthenticatedClientAsync();
        using (factory)
        using (client)
        {
            // Sending refreshToken in Authorization: Bearer header
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", refreshToken);

            foreach (var route in ProtectedRoutes)
            {
                var response = await client.GetAsync(route);
                Assert.True(
                    response.StatusCode == HttpStatusCode.Unauthorized,
                    $"Expected 401 Unauthorized for '{route}' when refresh token used as access token, but got {response.StatusCode}."
                );
            }
        }
    }

    [Fact]
    public async Task ProtectedRoutes_WithValidAccessToken_ReturnExpectedNon401Status()
    {
        var (client, factory, _, accessToken, _) = await CreateAuthenticatedClientAsync();
        using (factory)
        using (client)
        {
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            // 1. /api/projects -> 200 OK
            var projectsResponse = await client.GetAsync("/api/projects");
            Assert.Equal(HttpStatusCode.OK, projectsResponse.StatusCode);

            // 2. /api/projects/scopes -> 200 OK
            var scopesResponse = await client.GetAsync("/api/projects/scopes");
            Assert.Equal(HttpStatusCode.OK, scopesResponse.StatusCode);

            // 3. /api/cards/context-cards -> 200 OK
            var cardsResponse = await client.GetAsync("/api/cards/context-cards");
            Assert.Equal(HttpStatusCode.OK, cardsResponse.StatusCode);
        }
    }

    [Fact]
    public async Task AuthRoutes_RemainAccessibleWithoutToken()
    {
        using var factory = new CustomWebApplicationFactory();
        using var client = factory.CreateClient();

        // 1. /api/auth/register (without token, with valid key -> 201)
        client.DefaultRequestHeaders.Add("X-Registration-Key", "valid-test-key-123");
        var regResponse = await client.PostAsJsonAsync("/api/auth/register", new { email = "open.route@tcc.edu.br" });
        Assert.Equal(HttpStatusCode.Created, regResponse.StatusCode);
        client.DefaultRequestHeaders.Remove("X-Registration-Key");

        // 2. /api/auth/login (without token -> reaches controller, 401 due to invalid credentials, not Bearer challenge)
        var loginResponse = await client.PostAsJsonAsync("/api/auth/login", new
        {
            email = "open.route@tcc.edu.br",
            password = "WrongPassword123!"
        });
        Assert.Equal(HttpStatusCode.Unauthorized, loginResponse.StatusCode);
        var loginError = await loginResponse.Content.ReadAsStringAsync();
        Assert.Contains("e-mail ou senha incorretos", loginError);

        // 3. /api/auth/refresh (without token -> reaches controller, 401 due to invalid refresh token, not Bearer challenge)
        var refreshResponse = await client.PostAsJsonAsync("/api/auth/refresh", new { refreshToken = "fake-refresh" });
        Assert.Equal(HttpStatusCode.Unauthorized, refreshResponse.StatusCode);
        var refreshError = await refreshResponse.Content.ReadAsStringAsync();
        Assert.Contains("token inválido ou expirado", refreshError);

        // 4. /api/auth/logout (without token -> reaches controller, returns 204 NoContent)
        var logoutResponse = await client.PostAsJsonAsync("/api/auth/logout", new { refreshToken = "fake-refresh" });
        Assert.Equal(HttpStatusCode.NoContent, logoutResponse.StatusCode);
    }
}
