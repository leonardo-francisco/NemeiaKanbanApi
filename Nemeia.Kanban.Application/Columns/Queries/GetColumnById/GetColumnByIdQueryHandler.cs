using AutoMapper;
using MediatR;
using Nemeia.Kanban.Application.Columns.DTOs;
using Nemeia.Kanban.Application.Common.Interfaces;
using Nemeia.Kanban.Application.Common.Models;
using Nemeia.Kanban.Domain.Boards.Interfaces;

namespace Nemeia.Kanban.Application.Columns.Queries.GetColumnById
{
    public sealed class GetColumnByIdQueryHandler(
     IBoardRepository boardRepository,
     ICurrentUserService currentUser,
     IMapper mapper)
     : IRequestHandler<
         GetColumnByIdQuery,
         Result<KanbanColumnDto>>
    {
        public async Task<Result<KanbanColumnDto>> Handle(
            GetColumnByIdQuery request,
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

            return Result.Success(
                mapper.Map<KanbanColumnDto>(
                    board.GetColumn(request.Id)));
        }
    }
}
