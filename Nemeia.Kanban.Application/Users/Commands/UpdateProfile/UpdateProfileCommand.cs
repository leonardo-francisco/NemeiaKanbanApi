using MediatR;
using Nemeia.Kanban.Application.Common.Models;
using Nemeia.Kanban.Application.Users.DTOs;

namespace Nemeia.Kanban.Application.Users.Commands.UpdateProfile
{
    public sealed record UpdateProfileCommand(
    string FullName,
    string? AvatarUrl
) : IRequest<Result<UserDto>>;
}
