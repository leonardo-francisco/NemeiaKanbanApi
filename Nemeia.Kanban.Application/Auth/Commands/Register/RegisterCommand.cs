using MediatR;
using Nemeia.Kanban.Application.Auth.DTOs;
using Nemeia.Kanban.Application.Common.Models;

namespace Nemeia.Kanban.Application.Auth.Commands.Register
{
    public sealed record RegisterCommand(
    string FullName,
    string Email,
    string Password,
    string ConfirmPassword
) : IRequest<Result<AuthResponseDto>>;
}
