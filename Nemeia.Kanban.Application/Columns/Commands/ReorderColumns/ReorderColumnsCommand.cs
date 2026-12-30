using MediatR;
using Nemeia.Kanban.Application.Common.Models;

namespace Nemeia.Kanban.Application.Columns.Commands.ReorderColumns
{
    public sealed record ColumnPosition(
    Guid ColumnId,
    int Position);

    public sealed record ReorderColumnsCommand(
        Guid BoardId,
        List<ColumnPosition> Columns
    ) : IRequest<Result>;
}
