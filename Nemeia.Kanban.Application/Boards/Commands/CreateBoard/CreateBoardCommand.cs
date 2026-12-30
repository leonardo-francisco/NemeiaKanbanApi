using MediatR;
using Nemeia.Kanban.Application.Boards.DTOs;
using Nemeia.Kanban.Application.Common.Models;

namespace Nemeia.Kanban.Application.Boards.Commands.CreateBoard
{
    public sealed record CreateBoardCommand(
    string Name,
    string? Description
) : IRequest<Result<BoardDto>>;
}
