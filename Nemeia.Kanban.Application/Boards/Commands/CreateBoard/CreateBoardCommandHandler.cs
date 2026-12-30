using AutoMapper;
using MediatR;
using Nemeia.Kanban.Application.Boards.DTOs;
using Nemeia.Kanban.Application.Common.Interfaces;
using Nemeia.Kanban.Application.Common.Models;
using Nemeia.Kanban.Domain.Boards.Entities;
using Nemeia.Kanban.Domain.Boards.Interfaces;
using Nemeia.Kanban.Domain.Shared.Interfaces;

namespace Nemeia.Kanban.Application.Boards.Commands.CreateBoard
{
    public sealed class CreateBoardCommandHandler(
    IBoardRepository boardRepository,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<CreateBoardCommand, Result<BoardDto>>
    {
        public async Task<Result<BoardDto>> Handle(
            CreateBoardCommand request,
            CancellationToken cancellationToken)
        {
            var board = new Board(
                currentUser.UserId,
                request.Name,
                request.Description);

            await boardRepository.AddAsync(
                board,
                cancellationToken);

            await unitOfWork.SaveChangesAsync(
                cancellationToken);

            return Result.Success(mapper.Map<BoardDto>(board));
        }
    }
}
