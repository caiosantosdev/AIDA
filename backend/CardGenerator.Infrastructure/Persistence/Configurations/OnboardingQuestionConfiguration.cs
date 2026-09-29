using CardGenerator.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CardGenerator.Infrastructure.Persistence.Configurations;

public class OnboardingQuestionConfiguration : IEntityTypeConfiguration<OnboardingQuestion>
{
    public void Configure(EntityTypeBuilder<OnboardingQuestion> builder)
    {
        builder.HasKey(q => q.Id);

        builder.Property(q => q.OnboardingSessionId)
            .IsRequired();

        builder.Property(q => q.QuestionText)
            .IsRequired()
            .HasColumnType("text");

        builder.Property(q => q.AnswerText)
            .IsRequired(false)
            .HasColumnType("text");

        builder.Property(q => q.ProjectPart)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(q => q.Order)
            .IsRequired();

        builder.Property(q => q.CreatedAt)
            .IsRequired();

        builder.Property(q => q.UpdatedAt)
            .IsRequired();
    }
}
