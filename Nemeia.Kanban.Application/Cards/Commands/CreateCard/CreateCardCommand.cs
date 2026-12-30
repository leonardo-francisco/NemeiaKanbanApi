using MediatR;
using Nemeia.Kanban.Application.Cards.DTOs;
using Nemeia.Kanban.Application.Common.Models;
using Nemeia.Kanban.Domain.Cards.Enums;

namespace Nemeia.Kanban.Application.Cards.Commands.CreateCard
{
    public sealed record CreateCardCommand(
    Guid ColumnId,
    string Title,
    string? Description,
    EPriority Priority,
    int Position,
    DateOnly? DueDate = null,
    Guid? AssignedUserId = null
) : IRequest<Result<KanbanCardDto>>;
}
