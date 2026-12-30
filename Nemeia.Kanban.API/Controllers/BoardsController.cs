using MediatR;
using Microsoft.AspNetCore.Mvc;
using Nemeia.Kanban.API.Contracts.Boards;
using Nemeia.Kanban.Application.Boards.Commands.CreateBoard;
using Nemeia.Kanban.Application.Boards.Commands.DeleteBoard;
using Nemeia.Kanban.Application.Boards.Commands.UpdateBoard;
using Nemeia.Kanban.Application.Boards.Queries.GetAllBoards;
using Nemeia.Kanban.Application.Boards.Queries.GetBoardById;

namespace Nemeia.Kanban.API.Controllers
{
    [Route("api/boards")]
    public sealed class BoardsController(ISender sender)
    : BaseController
    {
        [HttpGet]
        public async Task<IActionResult> GetAll(
            CancellationToken cancellationToken)
        {
            var result = await sender.Send(
                new GetAllBoardsQuery(),
                cancellationToken);

            return HandleResult(result);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(
            Guid id,
            CancellationToken cancellationToken)
        {
            var result = await sender.Send(
                new GetBoardByIdQuery(id),
                cancellationToken);

            return HandleResult(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateBoardCommand command,
            CancellationToken cancellationToken)
        {
            var result = await sender.Send(
                command,
                cancellationToken);

            return HandleCreated(
                result,
                nameof(GetById),
                board => new { id = board.Id });
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(
            Guid id,
            [FromBody] UpdateBoardRequest request,
            CancellationToken cancellationToken)
        {
            var command = new UpdateBoardCommand(
                id,
                request.Name,
                request.Description);

            var result = await sender.Send(
                command,
                cancellationToken);

            return HandleResult(result);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(
            Guid id,
            CancellationToken cancellationToken)
        {
            var result = await sender.Send(
                new DeleteBoardCommand(id),
                cancellationToken);

            return HandleResult(result);
        }
    }
}
