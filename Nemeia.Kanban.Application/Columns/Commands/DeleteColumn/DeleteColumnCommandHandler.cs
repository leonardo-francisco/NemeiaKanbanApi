using MediatR;
using Nemeia.Kanban.Application.Common.Interfaces;
using Nemeia.Kanban.Application.Common.Models;
using Nemeia.Kanban.Domain.Boards.Interfaces;
using Nemeia.Kanban.Domain.Shared.Interfaces;

namespace Nemeia.Kanban.Application.Columns.Commands.DeleteColumn
{
    public sealed class DeleteColumnCommandHandler(
    IBoardRepository boardRepository,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteColumnCommand, Result>
    {
        public async Task<Result> Handle(
            DeleteColumnCommand request,
            CancellationToken cancellationToken)
        {
            var board = await boardRepository.GetByColumnIdAsync(
                request.Id,
                currentUser.UserId,
                cancellationToken);

            if (board is null)
            {
                return Result.Failure(
                    Error.NotFound("Column not found."));
            }

            board.RemoveColumn(request.Id);

            await unitOfWork.SaveChangesAsync(
                cancellationToken);

            return Result.Success();
        }
    }
}
