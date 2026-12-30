namespace Nemeia.Kanban.Application.Common.Models
{
    public sealed record TokenResult(
    string AccessToken,
    DateTime ExpiresAt);
}
