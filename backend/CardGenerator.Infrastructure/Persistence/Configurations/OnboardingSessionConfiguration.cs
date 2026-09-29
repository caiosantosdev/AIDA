using CardGenerator.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CardGenerator.Infrastructure.Persistence.Configurations;

public class OnboardingSessionConfiguration : IEntityTypeConfiguration<OnboardingSession>
{
    public void Configure(EntityTypeBuilder<OnboardingSession> builder)
    {
        builder.HasKey(s => s.Id);

        builder.Property(s => s.ProjectId)
            .IsRequired();

        builder.Property(s => s.CompletedAt)
            .IsRequired(false);

        builder.Property(s => s.CreatedAt)
            .IsRequired();

        builder.Property(s => s.UpdatedAt)
            .IsRequired();

        builder.Ignore(s => s.IsCompleted);

        builder.HasMany(s => s.Questions)
            .WithOne(q => q.OnboardingSession)
            .HasForeignKey(q => q.OnboardingSessionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
