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

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
