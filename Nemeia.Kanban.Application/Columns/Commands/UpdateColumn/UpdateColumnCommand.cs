using MediatR;
using Nemeia.Kanban.Application.Columns.DTOs;
using Nemeia.Kanban.Application.Common.Models;

namespace Nemeia.Kanban.Application.Columns.Commands.UpdateColumn
{
    public sealed record UpdateColumnCommand(
     Guid Id,
     string Name,
     string Color,
     bool? IsCompletedColumn = null
 ) : IRequest<Result<KanbanColumnDto>>;
}
