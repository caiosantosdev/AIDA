using CardGenerator.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CardGenerator.Infrastructure.Persistence.Configurations;

public class TicketDraftConfiguration : IEntityTypeConfiguration<TicketDraft>
{
    public void Configure(EntityTypeBuilder<TicketDraft> builder)
    {
        builder.HasKey(t => t.Id);

        builder.Property(t => t.ChatId)
            .IsRequired();

        builder.Property(t => t.TicketNumber)
            .IsRequired();

        builder.Property(t => t.Title)
            .IsRequired()
            .HasMaxLength(250);

        builder.Property(t => t.Content)
            .IsRequired()
            .HasColumnType("text");

        builder.Property(t => t.IsChosen)
            .IsRequired();

        builder.Property(t => t.CreatedAt)
            .IsRequired();

        builder.Property(t => t.UpdatedAt)
            .IsRequired();
    }
}
