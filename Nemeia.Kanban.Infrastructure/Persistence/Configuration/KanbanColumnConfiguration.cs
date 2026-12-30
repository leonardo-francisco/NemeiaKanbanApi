using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Nemeia.Kanban.Domain.Columns.Entities;

namespace Nemeia.Kanban.Infrastructure.Persistence.Configuration
{
    public sealed class KanbanColumnConfiguration
    : EntityConfiguration<KanbanColumn>
    {
        public override void Configure(
            EntityTypeBuilder<KanbanColumn> builder)
        {
            base.Configure(builder);

            builder.ToTable("Columns", table =>
            {
                table.HasCheckConstraint(
                    "CK_Columns_Position",
                    "[Position] >= 0");
            });

            builder.Property(column => column.BoardId)
                .IsRequired();

            builder.Property(column => column.Name)
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(column => column.Color)
                .HasMaxLength(7)
                .IsUnicode(false)
                .IsRequired();

            builder.Property(column => column.Position)
                .IsRequired();

            builder.Property(column => column.IsCompletedColumn)
                .IsRequired();

            // Relationships

            builder.HasMany(column => column.Cards)
                .WithOne()
                .HasForeignKey(card => card.ColumnId)
                .OnDelete(DeleteBehavior.Cascade);

            // Backing field

            builder.Navigation(column => column.Cards)
                .HasField("_cards")
                .UsePropertyAccessMode(PropertyAccessMode.Field);

            // Indexes

            builder.HasIndex(column => new
            {
                column.BoardId,
                column.Position
            })
            .HasDatabaseName("IX_Columns_BoardId_Position");

            builder.HasIndex(column => new
            {
                column.BoardId,
                column.Name
            })
            .IsUnique()
            .HasDatabaseName("UX_Columns_BoardId_Name");
        }
    }
}
