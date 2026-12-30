using AutoMapper;
using MediatR;
using Nemeia.Kanban.Application.Boards.DTOs;
using Nemeia.Kanban.Application.Common.Interfaces;
using Nemeia.Kanban.Application.Common.Models;
using Nemeia.Kanban.Domain.Boards.Interfaces;
using Nemeia.Kanban.Domain.Shared.Interfaces;

namespace Nemeia.Kanban.Application.Boards.Commands.UpdateBoard
{
    public sealed class UpdateBoardCommandHandler(
    IBoardRepository boardRepository,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<UpdateBoardCommand, Result<BoardDto>>
    {
        public async Task<Result<BoardDto>> Handle(
            UpdateBoardCommand request,
            CancellationToken cancellationToken)
        {
            var board = await boardRepository.GetByIdAsync(
                request.Id,
                currentUser.UserId,
                cancellationToken);

            if (board is null)
            {
                return Result.Failure<BoardDto>(
                    Error.NotFound("Board not found."));
            }

            board.Update(
                request.Name,
                request.Description);

            await unitOfWork.SaveChangesAsync(
                cancellationToken);

            return Result.Success(mapper.Map<BoardDto>(board));
        }
    }
}
