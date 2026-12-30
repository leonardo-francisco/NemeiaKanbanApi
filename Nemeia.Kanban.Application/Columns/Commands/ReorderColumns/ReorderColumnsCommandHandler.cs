using MediatR;
using Nemeia.Kanban.Application.Common.Interfaces;
using Nemeia.Kanban.Application.Common.Models;
using Nemeia.Kanban.Domain.Boards.Interfaces;
using Nemeia.Kanban.Domain.Shared.Interfaces;

namespace Nemeia.Kanban.Application.Columns.Commands.ReorderColumns
{
    public sealed class ReorderColumnsCommandHandler(
    IBoardRepository boardRepository,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ReorderColumnsCommand, Result>
    {
        public async Task<Result> Handle(
            ReorderColumnsCommand request,
            CancellationToken cancellationToken)
        {
            var board = await boardRepository.GetByIdAsync(
                request.BoardId,
                currentUser.UserId,
                cancellationToken);

            if (board is null)
            {
                return Result.Failure(
                    Error.NotFound("Board not found."));
            }

            var positions = request.Columns.ToDictionary(
                column => column.ColumnId,
                column => column.Position);

            board.ReorderColumns(positions);

            await unitOfWork.SaveChangesAsync(
                cancellationToken);

            return Result.Success();
        }
    }
}
