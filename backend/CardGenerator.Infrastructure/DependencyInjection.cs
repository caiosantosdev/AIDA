using CardGenerator.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CardGenerator.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        services.AddDbContext<AppDbContext>(options =>
        {
            options.UseNpgsql(connectionString)
                   .UseSnakeCaseNamingConvention();
        });

        services.AddScoped<CardGenerator.Domain.Interfaces.IProjectRepository, CardGenerator.Infrastructure.Persistence.Repositories.ProjectRepository>();
        services.AddScoped<CardGenerator.Domain.Interfaces.IOnboardingSessionRepository, CardGenerator.Infrastructure.Persistence.Repositories.OnboardingSessionRepository>();
        services.AddScoped<CardGenerator.Domain.Interfaces.IChatRepository, CardGenerator.Infrastructure.Persistence.Repositories.ChatRepository>();
        services.AddScoped<CardGenerator.Domain.Interfaces.IIaService, CardGenerator.Infrastructure.Services.MockIaService>();
        services.AddSingleton<CardGenerator.Domain.Interfaces.IPromptProvider, CardGenerator.Infrastructure.Prompts.EmbeddedPromptProvider>();

        return services;
    }
}
