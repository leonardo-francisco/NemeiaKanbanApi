using AutoMapper;
using MediatR;
using Nemeia.Kanban.Application.Cards.DTOs;
using Nemeia.Kanban.Application.Common.Interfaces;
using Nemeia.Kanban.Application.Common.Models;
using Nemeia.Kanban.Domain.Boards.Entities;
using Nemeia.Kanban.Domain.Boards.Interfaces;
using Nemeia.Kanban.Domain.Shared.Interfaces;

namespace Nemeia.Kanban.Application.Cards.Commands.UpdateCard
{
    public sealed class UpdateCardCommandHandler(
    IBoardRepository boardRepository,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<
        UpdateCardCommand,
        Result<KanbanCardDto>>
    {
        public async Task<Result<KanbanCardDto>> Handle(
            UpdateCardCommand request,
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

            if (request.AssignedUserId.HasValue &&
                request.AssignedUserId != board.UserId)
            {
                return Result.Failure<KanbanCardDto>(
                    Error.Validation(
                        "Only the board owner can be assigned."));
            }

            board.UpdateCard(
                request.Id,
                request.Title,
                request.Description,
                request.Priority,
                request.DueDate,
                request.AssignedUserId);

            return Result.Success(
                await SaveAndMapAsync(board, request.Id,
                    cancellationToken));
        }

        private async Task<KanbanCardDto> SaveAndMapAsync(
            Board board,
            Guid cardId,
            CancellationToken cancellationToken)
        {
            await unitOfWork.SaveChangesAsync(
                cancellationToken);

            return mapper.Map<KanbanCardDto>(
                board.GetCard(cardId));
        }
    }
}
