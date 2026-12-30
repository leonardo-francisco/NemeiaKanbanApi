using MediatR;
using Nemeia.Kanban.Application.Cards.DTOs;
using Nemeia.Kanban.Application.Common.Models;
using Nemeia.Kanban.Domain.Cards.Enums;

namespace Nemeia.Kanban.Application.Cards.Commands.UpdateCard
{
    public sealed record UpdateCardCommand(
    Guid Id,
    string Title,
    string? Description,
    EPriority Priority,
    DateOnly? DueDate,
    Guid? AssignedUserId
) : IRequest<Result<KanbanCardDto>>;
}
