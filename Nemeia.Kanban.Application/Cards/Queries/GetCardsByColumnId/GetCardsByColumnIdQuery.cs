using MediatR;
using Nemeia.Kanban.Application.Cards.DTOs;
using Nemeia.Kanban.Application.Common.Models;

namespace Nemeia.Kanban.Application.Cards.Queries.GetCardsByColumnId
{
    public sealed record GetCardsByColumnIdQuery(Guid ColumnId)
    : IRequest<Result<List<KanbanCardDto>>>;
}
