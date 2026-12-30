using AutoMapper;
using MediatR;
using Nemeia.Kanban.Application.Cards.DTOs;
using Nemeia.Kanban.Application.Common.Interfaces;
using Nemeia.Kanban.Application.Common.Models;
using Nemeia.Kanban.Domain.Boards.Interfaces;

namespace Nemeia.Kanban.Application.Cards.Queries.GetCardById
{
    public sealed class GetCardByIdQueryHandler(
    IBoardRepository boardRepository,
    ICurrentUserService currentUser,
    IMapper mapper)
    : IRequestHandler<
        GetCardByIdQuery,
        Result<KanbanCardDto>>
    {
        public async Task<Result<KanbanCardDto>> Handle(
            GetCardByIdQuery request,
            CancellationToken cancellationToken)
        {
            var board = await boardRepository.GetByCardIdAsync(
                request.Id,
                currentUser.UserId,
                cancellationToken);

            if (board is null)
            {
                return Result.Failure<KanbanCardDto>(
                    Error.NotFound("Card not found."));
            }

            return Result.Success(
                mapper.Map<KanbanCardDto>(
                    board.GetCard(request.Id)));
        }
    }
}
