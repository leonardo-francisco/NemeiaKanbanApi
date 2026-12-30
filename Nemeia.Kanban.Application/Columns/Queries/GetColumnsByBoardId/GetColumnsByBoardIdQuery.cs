using MediatR;
using Nemeia.Kanban.Application.Columns.DTOs;
using Nemeia.Kanban.Application.Common.Models;

namespace Nemeia.Kanban.Application.Columns.Queries.GetColumnsByBoardId
{
    public sealed record GetColumnsByBoardIdQuery(Guid BoardId)
    : IRequest<Result<List<KanbanColumnDto>>>;
}
