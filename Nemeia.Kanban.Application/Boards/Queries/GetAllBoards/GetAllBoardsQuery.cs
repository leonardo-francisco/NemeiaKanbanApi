using MediatR;
using Nemeia.Kanban.Application.Boards.DTOs;
using Nemeia.Kanban.Application.Common.Models;

namespace Nemeia.Kanban.Application.Boards.Queries.GetAllBoards
{
    public sealed record GetAllBoardsQuery
    : IRequest<Result<List<BoardDto>>>;
}
