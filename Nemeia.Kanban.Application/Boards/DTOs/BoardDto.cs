using Nemeia.Kanban.Application.Columns.DTOs;

namespace Nemeia.Kanban.Application.Boards.DTOs
{
    public sealed class BoardDto
    {
        public Guid Id { get; set; }

        public Guid UserId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public int TotalTasks { get; set; }

        public int CompletedTasks { get; set; }

        public int Progress { get; set; }

        public List<KanbanColumnDto> Columns { get; set; } = [];

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}
