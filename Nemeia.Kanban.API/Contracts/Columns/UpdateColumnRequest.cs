namespace Nemeia.Kanban.API.Contracts.Columns
{
    public sealed record UpdateColumnRequest(
    string Name,
    string Color,
    bool? IsCompletedColumn = null);
}
