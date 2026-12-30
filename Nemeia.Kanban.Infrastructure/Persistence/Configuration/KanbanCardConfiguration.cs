using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Nemeia.Kanban.Domain.Cards.Entities;
using Nemeia.Kanban.Domain.Users.Entities;

namespace Nemeia.Kanban.Infrastructure.Persistence.Configuration
{
    public sealed class KanbanCardConfiguration
    : EntityConfiguration<KanbanCard>
    {
        public override void Configure(
            EntityTypeBuilder<KanbanCard> builder)
        {
            base.Configure(builder);

            builder.ToTable("Cards", table =>
            {
                table.HasCheckConstraint(
                    "CK_Cards_Position",
                    "[Position] >= 0");

                table.HasCheckConstraint(
                    "CK_Cards_Priority",
                    "[Priority] IN (1, 2, 3)");
            });

            builder.Property(card => card.ColumnId)
                .IsRequired();

            builder.Property(card => card.Title)
                .HasMaxLength(150)
                .IsRequired();

            builder.Property(card => card.Description)
                .HasMaxLength(2000)
                .IsRequired(false);

            builder.Property(card => card.Priority)
                .HasConversion<int>()
                .IsRequired();

            builder.Property(card => card.Position)
                .IsRequired();

            builder.Property(card => card.DueDate)
                .HasColumnType("date")
                .IsRequired(false);

            builder.Property(card => card.AssignedUserId)
                .IsRequired(false);

            // Relationships

            builder.HasOne<User>()
                .WithMany()
                .HasForeignKey(card => card.AssignedUserId)
                .OnDelete(DeleteBehavior.NoAction);

            // Indexes

            builder.HasIndex(card => new
            {
                card.ColumnId,
                card.Position
            })
            .HasDatabaseName("IX_Cards_ColumnId_Position");

            builder.HasIndex(card => card.AssignedUserId)
                .HasDatabaseName("IX_Cards_AssignedUserId");

            builder.HasIndex(card => card.DueDate)
                .HasDatabaseName("IX_Cards_DueDate");
        }
    }
}
