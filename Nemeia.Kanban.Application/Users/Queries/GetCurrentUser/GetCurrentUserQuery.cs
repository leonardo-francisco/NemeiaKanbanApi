using MediatR;
using Nemeia.Kanban.Application.Common.Models;
using Nemeia.Kanban.Application.Users.DTOs;

namespace Nemeia.Kanban.Application.Users.Queries.GetCurrentUser
{
    public sealed record GetCurrentUserQuery
    : IRequest<Result<UserDto>>;
}
