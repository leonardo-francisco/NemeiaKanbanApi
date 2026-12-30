using MediatR;
using Nemeia.Kanban.Application.Common.Interfaces;
using Nemeia.Kanban.Application.Common.Models;
using Nemeia.Kanban.Domain.Boards.Interfaces;
using Nemeia.Kanban.Domain.Shared.Interfaces;

namespace Nemeia.Kanban.Application.Boards.Commands.DeleteBoard
{
    public sealed class DeleteBoardCommandHandler(
    IBoardRepository boardRepository,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteBoardCommand, Result>
    {
        public async Task<Result> Handle(
            DeleteBoardCommand request,
            CancellationToken cancellationToken)
        {
            var board = await boardRepository.GetByIdAsync(
                request.Id,
                currentUser.UserId,
                cancellationToken);

            if (board is null)
            {
                return Result.Failure(
                    Error.NotFound("Board not found."));
            }

            boardRepository.Delete(board);

            await unitOfWork.SaveChangesAsync(
                cancellationToken);

            return Result.Success();
        }
    }
}
