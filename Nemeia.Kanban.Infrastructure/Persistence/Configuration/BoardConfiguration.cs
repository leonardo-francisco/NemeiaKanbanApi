using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Nemeia.Kanban.Domain.Boards.Entities;
using Nemeia.Kanban.Domain.Users.Entities;

namespace Nemeia.Kanban.Infrastructure.Persistence.Configuration
{
    public sealed class BoardConfiguration
    : EntityConfiguration<Board>
    {
        public override void Configure(
            EntityTypeBuilder<Board> builder)
        {
            base.Configure(builder);

            builder.ToTable("Boards");

            builder.Property(board => board.UserId)
                .IsRequired();

            builder.Property(board => board.Name)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(board => board.Description)
                .HasMaxLength(500)
                .IsRequired(false);

            // Calculated properties

            builder.Ignore(board => board.TotalTasks);

            builder.Ignore(board => board.CompletedTasks);

            builder.Ignore(board => board.Progress);

            // Relationships

            builder.HasOne<User>()
                .WithMany()
                .HasForeignKey(board => board.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(board => board.Columns)
                .WithOne()
                .HasForeignKey(column => column.BoardId)
                .OnDelete(DeleteBehavior.Cascade);

            // Backing field

            builder.Navigation(board => board.Columns)
                .HasField("_columns")
                .UsePropertyAccessMode(PropertyAccessMode.Field);

            // Optimistic concurrency

            builder.Property<byte[]>("RowVersion")
                .IsRowVersion();

            // Indexes

            builder.HasIndex(board => board.UserId)
                .HasDatabaseName("IX_Boards_UserId");
        }
    }
}
