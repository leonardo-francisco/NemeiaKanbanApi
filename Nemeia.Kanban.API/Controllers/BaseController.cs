using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Nemeia.Kanban.Application.Common.Models;

namespace Nemeia.Kanban.API.Controllers
{
    [ApiController]
    [Authorize]
    public abstract class BaseController : ControllerBase
    {
        protected IActionResult HandleResult<T>(
            Result<T> result)
        {
            if (result.IsSuccess)
                return Ok(result.Value);

            return HandleError(result.Error);
        }

        protected IActionResult HandleResult(
            Result result)
        {
            if (result.IsSuccess)
                return NoContent();

            return HandleError(result.Error);
        }

        protected IActionResult HandleCreated<T>(
            Result<T> result,
            string actionName,
            Func<T, object> routeValues)
        {
            if (result.IsFailure)
                return HandleError(result.Error);

            return CreatedAtAction(
                actionName,
                routeValues(result.Value),
                result.Value);
        }

        private IActionResult HandleError(Error error)
        {
            var statusCode = error.Type switch
            {
                ErrorType.Validation =>
                    StatusCodes.Status400BadRequest,

                ErrorType.Unauthorized =>
                    StatusCodes.Status401Unauthorized,

                ErrorType.Forbidden =>
                    StatusCodes.Status403Forbidden,

                ErrorType.NotFound =>
                    StatusCodes.Status404NotFound,

                ErrorType.Conflict =>
                    StatusCodes.Status409Conflict,

                _ => StatusCodes.Status500InternalServerError
            };

            return Problem(
                statusCode: statusCode,
                title: error.Code,
                detail: statusCode == 500
                    ? "An unexpected error occurred."
                    : error.Message,
                instance: HttpContext.Request.Path.Value);
        }
    }
}
