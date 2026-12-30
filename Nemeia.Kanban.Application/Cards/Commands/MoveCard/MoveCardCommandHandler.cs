using AutoMapper;
using MediatR;
using Nemeia.Kanban.Application.Cards.DTOs;
using Nemeia.Kanban.Application.Common.Interfaces;
using Nemeia.Kanban.Application.Common.Models;
using Nemeia.Kanban.Domain.Boards.Interfaces;
using Nemeia.Kanban.Domain.Shared.Interfaces;

namespace Nemeia.Kanban.Application.Cards.Commands.MoveCard
{
    public sealed class MoveCardCommandHandler(
    IBoardRepository boardRepository,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<
        MoveCardCommand,
        Result<KanbanCardDto>>
    {
        public async Task<Result<KanbanCardDto>> Handle(
            MoveCardCommand request,
            CancellationToken cancellationToken)
        {
            var board = await boardRepository.GetByCardIdAsync(
                request.Id,
                currentUser.UserId,
                cancellationToken);

            if (board is null)
            {
                return Result.Failure<KanbanCardDto>(
                    Error.NotFound("Card not found."));
            }

            if (!board.Columns.Any(
                column => column.Id == request.TargetColumnId))
            {
                return Result.Failure<KanbanCardDto>(
                    Error.NotFound("Target column not found."));
            }

            board.MoveCard(
                request.Id,
                request.TargetColumnId,
                request.TargetPosition);

            await unitOfWork.SaveChangesAsync(
                cancellationToken);

            return Result.Success(
                mapper.Map<KanbanCardDto>(
                    board.GetCard(request.Id)));
        }
    }
}
