using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Nemeia.Kanban.Application.Auth.Commands.Login;
using Nemeia.Kanban.Application.Auth.Commands.Register;

namespace Nemeia.Kanban.API.Controllers
{
    [Route("api/auth")]
    [EnableRateLimiting("auth")]
    public sealed class AuthController(ISender sender)
    : BaseController
    {
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login(
            [FromBody] LoginCommand command,
            CancellationToken cancellationToken)
        {
            var result = await sender.Send(
                command,
                cancellationToken);

            return HandleResult(result);
        }

        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register(
            [FromBody] RegisterCommand command,
            CancellationToken cancellationToken)
        {
            var result = await sender.Send(
                command,
                cancellationToken);

            return HandleResult(result);
        }
    }
}
