using MediatR;
using Microsoft.AspNetCore.Mvc;
using Nemeia.Kanban.API.Contracts.Users;
using Nemeia.Kanban.Application.Users.Commands.ChangePassword;
using Nemeia.Kanban.Application.Users.Commands.UpdateProfile;
using Nemeia.Kanban.Application.Users.Queries.GetCurrentUser;

namespace Nemeia.Kanban.API.Controllers
{
    [Route("api/users")]
    public sealed class UsersController(ISender sender)
    : BaseController
    {
        [HttpGet("me")]
        public async Task<IActionResult> GetCurrentUser(
            CancellationToken cancellationToken)
        {
            var result = await sender.Send(
                new GetCurrentUserQuery(),
                cancellationToken);

            return HandleResult(result);
        }

        [HttpPut("me")]
        public async Task<IActionResult> UpdateProfile(
            [FromBody] UpdateProfileRequest request,
            CancellationToken cancellationToken)
        {
            var command = new UpdateProfileCommand(
                request.FullName,
                request.AvatarUrl);

            var result = await sender.Send(
                command,
                cancellationToken);

            return HandleResult(result);
        }

        [HttpPut("password")]
        public async Task<IActionResult> ChangePassword(
            [FromBody] ChangePasswordCommand command,
            CancellationToken cancellationToken)
        {
            var result = await sender.Send(
                command,
                cancellationToken);

            return HandleResult(result);
        }
    }
}
