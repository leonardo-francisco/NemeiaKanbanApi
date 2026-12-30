using MediatR;
using Nemeia.Kanban.Application.Auth.DTOs;
using Nemeia.Kanban.Application.Common.Models;

namespace Nemeia.Kanban.Application.Auth.Commands.Login
{
    public sealed record LoginCommand(
    string Email,
    string Password,
    bool RememberMe = false
) : IRequest<Result<AuthResponseDto>>;
}
