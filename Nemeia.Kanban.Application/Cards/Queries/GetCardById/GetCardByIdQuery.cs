using MediatR;
using Nemeia.Kanban.Application.Cards.DTOs;
using Nemeia.Kanban.Application.Common.Models;

namespace Nemeia.Kanban.Application.Cards.Queries.GetCardById
{
    public sealed record GetCardByIdQuery(Guid Id)
    : IRequest<Result<KanbanCardDto>>;
}
