using AutoMapper;
using MediatR;
using Nemeia.Kanban.Application.Boards.DTOs;
using Nemeia.Kanban.Application.Common.Interfaces;
using Nemeia.Kanban.Application.Common.Models;
using Nemeia.Kanban.Domain.Boards.Interfaces;

namespace Nemeia.Kanban.Application.Boards.Queries.GetBoardById
{
    public sealed class GetBoardByIdQueryHandler(
    IBoardRepository boardRepository,
    ICurrentUserService currentUser,
    IMapper mapper)
    : IRequestHandler<GetBoardByIdQuery, Result<BoardDto>>
    {
        public async Task<Result<BoardDto>> Handle(
            GetBoardByIdQuery request,
            CancellationToken cancellationToken)
        {
            var board = await boardRepository.GetByIdAsync(
                request.Id,
                currentUser.UserId,
                cancellationToken);

            if (board is null)
            {
                return Result.Failure<BoardDto>(
                    Error.NotFound("Board not found."));
            }

            return Result.Success(mapper.Map<BoardDto>(board));
        }
    }
}
