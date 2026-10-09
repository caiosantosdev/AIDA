using CardGenerator.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CardGenerator.Infrastructure.Persistence.Configurations;

public class GrillMeQuestionConfiguration : IEntityTypeConfiguration<GrillMeQuestion>
{
    public void Configure(EntityTypeBuilder<GrillMeQuestion> builder)
    {
        builder.HasKey(q => q.Id);

        builder.Property(q => q.ChatId)
            .IsRequired();

        builder.Property(q => q.Order)
            .IsRequired();

        builder.Property(q => q.Text)
            .IsRequired()
            .HasColumnType("text");

        builder.Property(q => q.Reason)
            .IsRequired(false)
            .HasColumnType("text");

        builder.Property(q => q.SuggestedAnswer)
            .IsRequired(false)
            .HasColumnType("text");

        builder.Property(q => q.Answer)
            .IsRequired(false)
            .HasColumnType("text");

        builder.Property(q => q.CreatedAt)
            .IsRequired();

        builder.Property(q => q.AnsweredAt)
            .IsRequired(false);

        builder.Ignore(q => q.IsAnswered);

        builder.HasOne(q => q.Chat)
            .WithMany(c => c.GrillMeQuestions)
            .HasForeignKey(q => q.ChatId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(q => new { q.ChatId, q.Order })
            .IsUnique();
    }
}

