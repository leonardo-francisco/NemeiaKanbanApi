using MediatR;
using Nemeia.Kanban.Application.Common.Interfaces;
using Nemeia.Kanban.Application.Common.Models;
using Nemeia.Kanban.Domain.Boards.Interfaces;
using Nemeia.Kanban.Domain.Shared.Interfaces;

namespace Nemeia.Kanban.Application.Cards.Commands.DeleteCard
{
    public sealed class DeleteCardCommandHandler(
    IBoardRepository boardRepository,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteCardCommand, Result>
    {
        public async Task<Result> Handle(
            DeleteCardCommand request,
            CancellationToken cancellationToken)
        {
            var board = await boardRepository.GetByCardIdAsync(
                request.Id,
                currentUser.UserId,
                cancellationToken);

            if (board is null)
            {
                return Result.Failure(
                    Error.NotFound("Card not found."));
            }

            board.RemoveCard(request.Id);

            await unitOfWork.SaveChangesAsync(
                cancellationToken);

            return Result.Success();
        }
    }
}
