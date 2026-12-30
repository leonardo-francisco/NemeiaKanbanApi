using AutoMapper;
using MediatR;
using Nemeia.Kanban.Application.Boards.DTOs;
using Nemeia.Kanban.Application.Common.Interfaces;
using Nemeia.Kanban.Application.Common.Models;
using Nemeia.Kanban.Domain.Boards.Interfaces;

namespace Nemeia.Kanban.Application.Boards.Queries.GetAllBoards
{
    public sealed class GetAllBoardsQueryHandler(
    IBoardRepository boardRepository,
    ICurrentUserService currentUser,
    IMapper mapper)
    : IRequestHandler<
        GetAllBoardsQuery,
        Result<List<BoardDto>>>
    {
        public async Task<Result<List<BoardDto>>> Handle(
            GetAllBoardsQuery request,
            CancellationToken cancellationToken)
        {
            var boards =
                await boardRepository.GetAllByUserIdAsync(
                    currentUser.UserId,
                    cancellationToken);

            var result = mapper.Map<List<BoardDto>>(boards);

            return Result.Success(result);
        }
    }
}
