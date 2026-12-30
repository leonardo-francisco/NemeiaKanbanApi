using AutoMapper;
using MediatR;
using Nemeia.Kanban.Application.Cards.DTOs;
using Nemeia.Kanban.Application.Common.Interfaces;
using Nemeia.Kanban.Application.Common.Models;
using Nemeia.Kanban.Domain.Boards.Interfaces;
using Nemeia.Kanban.Domain.Shared.Interfaces;

namespace Nemeia.Kanban.Application.Cards.Commands.CreateCard
{
    public sealed class CreateCardCommandHandler(
    IBoardRepository boardRepository,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<
        CreateCardCommand,
        Result<KanbanCardDto>>
    {
        public async Task<Result<KanbanCardDto>> Handle(
            CreateCardCommand request,
            CancellationToken cancellationToken)
        {
            var board = await boardRepository.GetByColumnIdAsync(
                request.ColumnId,
                currentUser.UserId,
                cancellationToken);

            if (board is null)
            {
                return Result.Failure<KanbanCardDto>(
                    Error.NotFound("Column not found."));
            }

            if (request.AssignedUserId.HasValue &&
                request.AssignedUserId != board.UserId)
            {
                return Result.Failure<KanbanCardDto>(
                    Error.Validation(
                        "Only the board owner can be assigned."));
            }

            var card = board.AddCard(
                request.ColumnId,
                request.Title,
                request.Description,
                request.Priority,
                request.Position,
                request.DueDate,
                request.AssignedUserId);

            await unitOfWork.SaveChangesAsync(
                cancellationToken);

            return Result.Success(
                mapper.Map<KanbanCardDto>(card));
        }
    }
}
