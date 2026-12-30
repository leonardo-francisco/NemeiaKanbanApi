using MediatR;
using Microsoft.AspNetCore.Mvc;
using Nemeia.Kanban.API.Contracts.Columns;
using Nemeia.Kanban.Application.Columns.Commands.CreateColumn;
using Nemeia.Kanban.Application.Columns.Commands.DeleteColumn;
using Nemeia.Kanban.Application.Columns.Commands.ReorderColumns;
using Nemeia.Kanban.Application.Columns.Commands.UpdateColumn;
using Nemeia.Kanban.Application.Columns.Queries.GetColumnById;
using Nemeia.Kanban.Application.Columns.Queries.GetColumnsByBoardId;

namespace Nemeia.Kanban.API.Controllers
{
    [Route("api/columns")]
    public sealed class ColumnsController(ISender sender)
    : BaseController
    {
        [HttpGet("board/{boardId:guid}")]
        public async Task<IActionResult> GetByBoardId(
            Guid boardId,
            CancellationToken cancellationToken)
        {
            var result = await sender.Send(
                new GetColumnsByBoardIdQuery(boardId),
                cancellationToken);

            return HandleResult(result);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(
            Guid id,
            CancellationToken cancellationToken)
        {
            var result = await sender.Send(
                new GetColumnByIdQuery(id),
                cancellationToken);

            return HandleResult(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateColumnCommand command,
            CancellationToken cancellationToken)
        {
            var result = await sender.Send(
                command,
                cancellationToken);

            return HandleCreated(
                result,
                nameof(GetById),
                column => new { id = column.Id });
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(
            Guid id,
            [FromBody] UpdateColumnRequest request,
            CancellationToken cancellationToken)
        {
            var command = new UpdateColumnCommand(
                id,
                request.Name,
                request.Color,
                request.IsCompletedColumn);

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
                new DeleteColumnCommand(id),
                cancellationToken);

            return HandleResult(result);
        }

        [HttpPatch("reorder")]
        public async Task<IActionResult> Reorder(
            [FromBody] ReorderColumnsCommand command,
            CancellationToken cancellationToken)
        {
            var result = await sender.Send(
                command,
                cancellationToken);

            return HandleResult(result);
        }
    }
}
