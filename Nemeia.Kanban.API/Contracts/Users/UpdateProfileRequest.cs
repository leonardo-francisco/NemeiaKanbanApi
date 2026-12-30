namespace Nemeia.Kanban.API.Contracts.Users
{
    public sealed record UpdateProfileRequest(
    string FullName,
    string? AvatarUrl);
}
