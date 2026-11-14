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
        services.AddScoped<CardGenerator.Domain.Interfaces.IUserRepository, CardGenerator.Infrastructure.Persistence.Repositories.UserRepository>();
        services.AddSingleton<CardGenerator.Domain.Interfaces.IPasswordHasher, CardGenerator.Infrastructure.Services.Pbkdf2PasswordHasher>();
        services.AddScoped<CardGenerator.Domain.Interfaces.IRefreshTokenRepository, CardGenerator.Infrastructure.Persistence.Repositories.RefreshTokenRepository>();

        services.AddMemoryCache();
        services.AddScoped<CardGenerator.Infrastructure.Persistence.Repositories.FeatureFlagRepository>();
        services.AddScoped<CardGenerator.Domain.Interfaces.IFeatureFlagRepository>(sp =>
            new CardGenerator.Infrastructure.Persistence.Repositories.CachedFeatureFlagRepository(
                sp.GetRequiredService<CardGenerator.Infrastructure.Persistence.Repositories.FeatureFlagRepository>(),
                sp.GetRequiredService<Microsoft.Extensions.Caching.Memory.IMemoryCache>()));

        services.AddSingleton(TimeProvider.System);
        services.AddSingleton<CardGenerator.Domain.Interfaces.ITokenService>(sp =>
        {
            var config = sp.GetRequiredService<IConfiguration>();
            var jwtSecret = config["Auth:JwtSecret"] 
                         ?? config["Auth__JwtSecret"];

            return new CardGenerator.Infrastructure.Services.JwtTokenService(jwtSecret!, sp.GetRequiredService<TimeProvider>());
        });

        var ticketOptions = CardGenerator.Infrastructure.Prompts.EmbeddedPromptProvider.BindOptions(configuration);
        services.AddSingleton(ticketOptions);
        services.AddSingleton<CardGenerator.Domain.Interfaces.IPromptProvider>(sp =>
            new CardGenerator.Infrastructure.Prompts.EmbeddedPromptProvider(sp.GetRequiredService<CardGenerator.Infrastructure.Configuration.TicketOptions>()));

        var llmOptions = new CardGenerator.Infrastructure.Configuration.LlmOptions();
        configuration.GetSection(CardGenerator.Infrastructure.Configuration.LlmOptions.SectionName).Bind(llmOptions);

        if (string.IsNullOrWhiteSpace(llmOptions.ApiKey))
        {
            llmOptions.ApiKey = configuration["DEEPSEEK_API_KEY"]
                             ?? configuration["LLM_API_KEY"]
                             ?? configuration["LLM__APIKEY"]
                             ?? Environment.GetEnvironmentVariable("LLM__APIKEY")
                             ?? Environment.GetEnvironmentVariable("DEEPSEEK_API_KEY")
                             ?? Environment.GetEnvironmentVariable("LLM_API_KEY");
        }

        if (string.IsNullOrWhiteSpace(llmOptions.Model))
        {
            llmOptions.Model = configuration["LLM__MODEL"]
                            ?? Environment.GetEnvironmentVariable("LLM__MODEL")
                            ?? CardGenerator.Infrastructure.Configuration.LlmOptions.DefaultModel;
        }

        if (string.IsNullOrWhiteSpace(llmOptions.BaseUrl))
        {
            llmOptions.BaseUrl = configuration["LLM__BASEURL"]
                              ?? Environment.GetEnvironmentVariable("LLM__BASEURL")
                              ?? "https://api.deepseek.com";
        }

        services.AddSingleton(llmOptions);

        if (string.IsNullOrWhiteSpace(llmOptions.ApiKey))
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("[AVISO] Chave de API da LLM não configurada (LLM__APIKEY ou DEEPSEEK_API_KEY). Utilizando MockLlmClient para ambiente local.");
            Console.ResetColor();
            services.AddSingleton<CardGenerator.Infrastructure.Llm.ILlmClient, CardGenerator.Infrastructure.Llm.MockLlmClient>();
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"[INFO] Chave de API configurada. Registrando DeepSeekLlmClient (Modelo: {llmOptions.Model}, Endpoint: {llmOptions.ResolveEndpoint()}).");
            Console.ResetColor();

            services.AddHttpClient<CardGenerator.Infrastructure.Llm.ILlmClient, CardGenerator.Infrastructure.Llm.DeepSeekLlmClient>(client =>
            {
                client.Timeout = TimeSpan.FromSeconds(llmOptions.TimeoutSeconds > 0
                    ? llmOptions.TimeoutSeconds
                    : CardGenerator.Infrastructure.Configuration.LlmOptions.DefaultTimeoutSeconds);
            });
        }

        services.AddScoped<CardGenerator.Domain.Interfaces.IIaService, CardGenerator.Infrastructure.Services.IaService>();

        return services;
    }
}
