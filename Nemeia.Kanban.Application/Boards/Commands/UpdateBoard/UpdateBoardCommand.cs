using MediatR;
using Nemeia.Kanban.Application.Boards.DTOs;
using Nemeia.Kanban.Application.Common.Models;

namespace Nemeia.Kanban.Application.Boards.Commands.UpdateBoard
{
    public sealed record UpdateBoardCommand(
    Guid Id,
    string Name,
    string? Description
) : IRequest<Result<BoardDto>>;
}
