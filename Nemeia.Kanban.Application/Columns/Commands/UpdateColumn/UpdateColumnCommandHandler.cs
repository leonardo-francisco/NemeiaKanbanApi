using AutoMapper;
using MediatR;
using Nemeia.Kanban.Application.Columns.DTOs;
using Nemeia.Kanban.Application.Common.Interfaces;
using Nemeia.Kanban.Application.Common.Models;
using Nemeia.Kanban.Domain.Boards.Interfaces;
using Nemeia.Kanban.Domain.Shared.Interfaces;

namespace Nemeia.Kanban.Application.Columns.Commands.UpdateColumn
{
    public sealed class UpdateColumnCommandHandler(
     IBoardRepository boardRepository,
     ICurrentUserService currentUser,
     IUnitOfWork unitOfWork,
     IMapper mapper)
     : IRequestHandler<
         UpdateColumnCommand,
         Result<KanbanColumnDto>>
    {
        public async Task<Result<KanbanColumnDto>> Handle(
            UpdateColumnCommand request,
            CancellationToken cancellationToken)
        {
            var board = await boardRepository.GetByColumnIdAsync(
                request.Id,
                currentUser.UserId,
                cancellationToken);

            if (board is null)
            {
                return Result.Failure<KanbanColumnDto>(
                    Error.NotFound("Column not found."));
            }

            board.UpdateColumn(
                request.Id,
                request.Name,
                request.Color);

            if (request.IsCompletedColumn.HasValue)
            {
                board.SetColumnAsCompleted(
                    request.Id,
                    request.IsCompletedColumn.Value);
            }

            await unitOfWork.SaveChangesAsync(
                cancellationToken);

            return Result.Success(
                mapper.Map<KanbanColumnDto>(
                    board.GetColumn(request.Id)));
        }
    }
}
