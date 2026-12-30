using MediatR;
using Nemeia.Kanban.Application.Columns.DTOs;
using Nemeia.Kanban.Application.Common.Models;

namespace Nemeia.Kanban.Application.Columns.Commands.CreateColumn
{
    public sealed record CreateColumnCommand(
    Guid BoardId,
    string Name,
    string Color,
    int Position,
    bool IsCompletedColumn = false
) : IRequest<Result<KanbanColumnDto>>;
}
