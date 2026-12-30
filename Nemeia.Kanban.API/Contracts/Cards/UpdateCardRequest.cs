using Nemeia.Kanban.Domain.Cards.Enums;

namespace Nemeia.Kanban.API.Contracts.Cards
{
    public sealed record UpdateCardRequest(
    string Title,
    string? Description,
    EPriority Priority,
    DateOnly? DueDate,
    Guid? AssignedUserId);
}
