using Nemeia.Kanban.Application.Cards.DTOs;

namespace Nemeia.Kanban.Application.Columns.DTOs
{
    public sealed class KanbanColumnDto
    {
        public Guid Id { get; set; }

        public Guid BoardId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Color { get; set; } = string.Empty;

        public int Position { get; set; }

        public bool IsCompletedColumn { get; set; }

        public List<KanbanCardDto> Cards { get; set; } = [];

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}
