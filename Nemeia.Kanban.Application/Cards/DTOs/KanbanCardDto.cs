using Nemeia.Kanban.Domain.Cards.Enums;

namespace Nemeia.Kanban.Application.Cards.DTOs
{
    public sealed class KanbanCardDto
    {
        public Guid Id { get; set; }

        public Guid ColumnId { get; set; }

        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        public EPriority Priority { get; set; }

        public int Position { get; set; }

        public DateOnly? DueDate { get; set; }

        public Guid? AssignedUserId { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}
