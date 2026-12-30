using MediatR;
using Nemeia.Kanban.Application.Columns.DTOs;
using Nemeia.Kanban.Application.Common.Models;

namespace Nemeia.Kanban.Application.Columns.Queries.GetColumnById
{
    public sealed record GetColumnByIdQuery(Guid Id)
    : IRequest<Result<KanbanColumnDto>>;
}
