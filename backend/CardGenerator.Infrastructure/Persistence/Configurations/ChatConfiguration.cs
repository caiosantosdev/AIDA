using CardGenerator.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CardGenerator.Infrastructure.Persistence.Configurations;

public class ChatConfiguration : IEntityTypeConfiguration<Chat>
{
    public void Configure(EntityTypeBuilder<Chat> builder)
    {
        builder.HasKey(c => c.Id);

        builder.Property(c => c.ProjectId)
            .IsRequired();

        builder.Property(c => c.UserInput)
            .IsRequired()
            .HasColumnType("text");

        builder.Property(c => c.CreatedAt)
            .IsRequired();

        builder.Property(c => c.UpdatedAt)
            .IsRequired();

        builder.Property(c => c.CurrentRound)
            .IsRequired()
            .HasDefaultValue(1);

        builder.Property(c => c.LastAssignedGrillMeOrder)
            .IsRequired()
            .HasDefaultValue(0);

        builder.HasMany(c => c.TicketDrafts)
            .WithOne(t => t.Chat)
            .HasForeignKey(t => t.ChatId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
