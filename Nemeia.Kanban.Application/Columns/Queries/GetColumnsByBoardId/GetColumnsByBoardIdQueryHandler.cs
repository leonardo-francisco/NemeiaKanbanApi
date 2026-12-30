using AutoMapper;
using MediatR;
using Nemeia.Kanban.Application.Columns.DTOs;
using Nemeia.Kanban.Application.Common.Interfaces;
using Nemeia.Kanban.Application.Common.Models;
using Nemeia.Kanban.Domain.Boards.Interfaces;

namespace Nemeia.Kanban.Application.Columns.Queries.GetColumnsByBoardId
{
    public sealed class GetColumnsByBoardIdQueryHandler(
    IBoardRepository boardRepository,
    ICurrentUserService currentUser,
    IMapper mapper)
    : IRequestHandler<
        GetColumnsByBoardIdQuery,
        Result<List<KanbanColumnDto>>>
    {
        public async Task<Result<List<KanbanColumnDto>>> Handle(
            GetColumnsByBoardIdQuery request,
            CancellationToken cancellationToken)
        {
            var board = await boardRepository.GetByIdAsync(
                request.BoardId,
                currentUser.UserId,
                cancellationToken);

            if (board is null)
            {
                return Result.Failure<List<KanbanColumnDto>>(
                    Error.NotFound("Board not found."));
            }

            var columns = mapper.Map<List<KanbanColumnDto>>(
                board.Columns.OrderBy(x => x.Position));

            return Result.Success(columns);
        }
    }
}
