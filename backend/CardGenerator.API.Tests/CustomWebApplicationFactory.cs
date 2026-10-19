using CardGenerator.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CardGenerator.API.Tests;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly string _dbName = Guid.NewGuid().ToString();
    public string? RegistrationKey { get; set; } = "valid-test-key-123";
    public string? JwtSecret { get; set; } = "a-very-long-test-jwt-secret-that-has-more-than-32-chars!";
    public TimeProvider? TimeProvider { get; set; }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            var descriptors = services.Where(d =>
                d.ServiceType == typeof(DbContextOptions<AppDbContext>) ||
                d.ServiceType == typeof(DbContextOptions) ||
                d.ServiceType == typeof(AppDbContext) ||
                (d.ServiceType.FullName != null && d.ServiceType.FullName.Contains("AppDbContext"))).ToList();

            foreach (var descriptor in descriptors)
            {
                services.Remove(descriptor);
            }

            services.AddDbContext<AppDbContext>(options =>
            {
                options.UseInMemoryDatabase(_dbName);
            });

            if (TimeProvider != null)
            {
                var timeDescriptors = services.Where(d => d.ServiceType == typeof(TimeProvider)).ToList();
                foreach (var descriptor in timeDescriptors)
                {
                    services.Remove(descriptor);
                }
                services.AddSingleton(TimeProvider);
            }
        });

        builder.ConfigureAppConfiguration((_, config) =>
        {
            var settings = new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] = "Host=localhost;Database=test",
                ["Llm:Provider"] = "Mock"
            };

            if (RegistrationKey != null)
            {
                settings["Auth:RegistrationKey"] = RegistrationKey;
            }

            if (JwtSecret != null)
            {
                settings["Auth:JwtSecret"] = JwtSecret;
            }

            config.AddInMemoryCollection(settings);
        });
    }
}
