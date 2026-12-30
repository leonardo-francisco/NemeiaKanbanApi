using AutoMapper;
using MediatR;
using Nemeia.Kanban.Application.Columns.DTOs;
using Nemeia.Kanban.Application.Common.Interfaces;
using Nemeia.Kanban.Application.Common.Models;
using Nemeia.Kanban.Domain.Boards.Interfaces;
using Nemeia.Kanban.Domain.Shared.Interfaces;

namespace Nemeia.Kanban.Application.Columns.Commands.CreateColumn
{
    public sealed class CreateColumnCommandHandler(
    IBoardRepository boardRepository,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<
        CreateColumnCommand,
        Result<KanbanColumnDto>>
    {
        public async Task<Result<KanbanColumnDto>> Handle(
            CreateColumnCommand request,
            CancellationToken cancellationToken)
        {
            var board = await boardRepository.GetByIdAsync(
                request.BoardId,
                currentUser.UserId,
                cancellationToken);

            if (board is null)
            {
                return Result.Failure<KanbanColumnDto>(
                    Error.NotFound("Board not found."));
            }

            var column = board.AddColumn(
                request.Name,
                request.Color,
                request.Position,
                request.IsCompletedColumn);

            await unitOfWork.SaveChangesAsync(
                cancellationToken);

            return Result.Success(
                mapper.Map<KanbanColumnDto>(column));
        }
    }
}
