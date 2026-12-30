using MediatR;
using Nemeia.Kanban.Application.Common.Models;

namespace Nemeia.Kanban.Application.Cards.Commands.DeleteCard
{
    public sealed record DeleteCardCommand(Guid Id)
    : IRequest<Result>;
}
