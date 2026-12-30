namespace Nemeia.Kanban.API.Contracts.Boards
{
    public sealed record UpdateBoardRequest(
    string Name,
    string? Description);
}
