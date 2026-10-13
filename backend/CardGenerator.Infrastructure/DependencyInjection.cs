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

        var ticketOptions = CardGenerator.Infrastructure.Prompts.EmbeddedPromptProvider.BindOptions(configuration);
        services.AddSingleton(ticketOptions);
        services.AddSingleton<CardGenerator.Domain.Interfaces.IPromptProvider>(sp =>
            new CardGenerator.Infrastructure.Prompts.EmbeddedPromptProvider(sp.GetRequiredService<CardGenerator.Infrastructure.Configuration.TicketOptions>()));

        var llmOptions = new CardGenerator.Infrastructure.Configuration.LlmOptions
        {
            Provider = configuration["Llm:Provider"] ?? "OpenAI",
            Model = configuration["Llm:Model"] ?? "gpt-4.1-mini",
            ApiKey = configuration["Llm:ApiKey"],
            BaseUrl = configuration["Llm:BaseUrl"]
        };
        services.AddSingleton(llmOptions);

        if (string.IsNullOrWhiteSpace(llmOptions.ApiKey))
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("[AVISO] Chave de API da LLM não configurada (Llm:ApiKey ou Llm__ApiKey). Utilizando MockLlmClient para ambiente local.");
            Console.ResetColor();
        }

        services.AddSingleton<CardGenerator.Infrastructure.Llm.ILlmClient, CardGenerator.Infrastructure.Llm.MockLlmClient>();
        services.AddScoped<CardGenerator.Domain.Interfaces.IIaService, CardGenerator.Infrastructure.Services.IaService>();

        return services;
    }
}
