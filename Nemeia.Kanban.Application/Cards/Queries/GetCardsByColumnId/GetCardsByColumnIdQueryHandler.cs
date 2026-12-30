using AutoMapper;
using MediatR;
using Nemeia.Kanban.Application.Cards.DTOs;
using Nemeia.Kanban.Application.Common.Interfaces;
using Nemeia.Kanban.Application.Common.Models;
using Nemeia.Kanban.Domain.Boards.Interfaces;

namespace Nemeia.Kanban.Application.Cards.Queries.GetCardsByColumnId
{
    public sealed class GetCardsByColumnIdQueryHandler(
    IBoardRepository boardRepository,
    ICurrentUserService currentUser,
    IMapper mapper)
    : IRequestHandler<
        GetCardsByColumnIdQuery,
        Result<List<KanbanCardDto>>>
    {
        public async Task<Result<List<KanbanCardDto>>> Handle(
            GetCardsByColumnIdQuery request,
            CancellationToken cancellationToken)
        {
            var board = await boardRepository.GetByColumnIdAsync(
                request.ColumnId,
                currentUser.UserId,
                cancellationToken);

            if (board is null)
            {
                return Result.Failure<List<KanbanCardDto>>(
                    Error.NotFound("Column not found."));
            }

            var column = board.GetColumn(request.ColumnId);

            var cards = mapper.Map<List<KanbanCardDto>>(
                column.Cards.OrderBy(x => x.Position));

            return Result.Success(cards);
        }
    }
}
