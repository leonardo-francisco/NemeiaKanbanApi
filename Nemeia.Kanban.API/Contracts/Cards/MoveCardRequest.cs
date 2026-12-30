namespace Nemeia.Kanban.API.Contracts.Cards
{
    public sealed record MoveCardRequest(
    Guid TargetColumnId,
    int TargetPosition);
}
