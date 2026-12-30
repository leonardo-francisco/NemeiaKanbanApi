using MediatR;
using Nemeia.Kanban.Application.Cards.DTOs;
using Nemeia.Kanban.Application.Common.Models;

namespace Nemeia.Kanban.Application.Cards.Commands.MoveCard
{
    public sealed record MoveCardCommand(
    Guid Id,
    Guid TargetColumnId,
    int TargetPosition
) : IRequest<Result<KanbanCardDto>>;
}
