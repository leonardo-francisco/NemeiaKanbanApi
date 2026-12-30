using MediatR;
using Nemeia.Kanban.Application.Boards.DTOs;
using Nemeia.Kanban.Application.Common.Models;

namespace Nemeia.Kanban.Application.Boards.Queries.GetBoardById
{
    public sealed record GetBoardByIdQuery(Guid Id)
     : IRequest<Result<BoardDto>>;
}
