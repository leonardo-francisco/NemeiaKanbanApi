using MediatR;
using Nemeia.Kanban.Application.Common.Models;

namespace Nemeia.Kanban.Application.Columns.Commands.DeleteColumn
{
    public sealed record DeleteColumnCommand(Guid Id)
    : IRequest<Result>;
}
