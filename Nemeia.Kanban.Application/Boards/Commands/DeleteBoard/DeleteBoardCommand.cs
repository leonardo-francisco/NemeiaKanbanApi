using MediatR;
using Nemeia.Kanban.Application.Common.Models;

namespace Nemeia.Kanban.Application.Boards.Commands.DeleteBoard
{
    public sealed record DeleteBoardCommand(Guid Id)
    : IRequest<Result>;
}
