using MediatR;
using Microsoft.AspNetCore.Mvc;
using Nemeia.Kanban.API.Contracts.Cards;
using Nemeia.Kanban.Application.Cards.Commands.CreateCard;
using Nemeia.Kanban.Application.Cards.Commands.DeleteCard;
using Nemeia.Kanban.Application.Cards.Commands.MoveCard;
using Nemeia.Kanban.Application.Cards.Commands.UpdateCard;
using Nemeia.Kanban.Application.Cards.Queries.GetCardById;
using Nemeia.Kanban.Application.Cards.Queries.GetCardsByColumnId;

namespace Nemeia.Kanban.API.Controllers
{
    [Route("api/cards")]
    public sealed class CardsController(ISender sender)
     : BaseController
    {
        [HttpGet("column/{columnId:guid}")]
        public async Task<IActionResult> GetByColumnId(
            Guid columnId,
            CancellationToken cancellationToken)
        {
            var result = await sender.Send(
                new GetCardsByColumnIdQuery(columnId),
                cancellationToken);

            return HandleResult(result);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(
            Guid id,
            CancellationToken cancellationToken)
        {
            var result = await sender.Send(
                new GetCardByIdQuery(id),
                cancellationToken);

            return HandleResult(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateCardCommand command,
            CancellationToken cancellationToken)
        {
            var result = await sender.Send(
                command,
                cancellationToken);

            return HandleCreated(
                result,
                nameof(GetById),
                card => new { id = card.Id });
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(
            Guid id,
            [FromBody] UpdateCardRequest request,
            CancellationToken cancellationToken)
        {
            var command = new UpdateCardCommand(
                id,
                request.Title,
                request.Description,
                request.Priority,
                request.DueDate,
                request.AssignedUserId);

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
                new DeleteCardCommand(id),
                cancellationToken);

            return HandleResult(result);
        }

        [HttpPatch("{id:guid}/move")]
        public async Task<IActionResult> Move(
            Guid id,
            [FromBody] MoveCardRequest request,
            CancellationToken cancellationToken)
        {
            var command = new MoveCardCommand(
                id,
                request.TargetColumnId,
                request.TargetPosition);

            var result = await sender.Send(
                command,
                cancellationToken);

            return HandleResult(result);
        }
    }
}
