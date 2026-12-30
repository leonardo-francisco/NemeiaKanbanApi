using MediatR;
using Nemeia.Kanban.Application.Common.Models;

namespace Nemeia.Kanban.Application.Users.Commands.ChangePassword
{
    public sealed record ChangePasswordCommand(
    string CurrentPassword,
    string NewPassword,
    string ConfirmPassword
) : IRequest<Result>;
}
