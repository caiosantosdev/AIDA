using CardGenerator.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CardGenerator.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<OnboardingSession> OnboardingSessions => Set<OnboardingSession>();
    public DbSet<OnboardingQuestion> OnboardingQuestions => Set<OnboardingQuestion>();
    public DbSet<Chat> Chats => Set<Chat>();
    public DbSet<TicketDraft> TicketDrafts => Set<TicketDraft>();
    public DbSet<GrillMeQuestion> GrillMeQuestions => Set<GrillMeQuestion>();
    public DbSet<User> Users => Set<User>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<FeatureFlag> FeatureFlags => Set<FeatureFlag>();

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        // Ids são gerados no domínio (Guid.NewGuid no construtor). Sem isso, o EF trata
        // entidades novas adicionadas a um aggregate já rastreado como Modified (UPDATE → 0 linhas).
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            var idProperty = entityType.FindProperty("Id");
            if (idProperty != null && idProperty.ClrType == typeof(Guid))
                idProperty.ValueGenerated = Microsoft.EntityFrameworkCore.Metadata.ValueGenerated.Never;
        }
    }
}
