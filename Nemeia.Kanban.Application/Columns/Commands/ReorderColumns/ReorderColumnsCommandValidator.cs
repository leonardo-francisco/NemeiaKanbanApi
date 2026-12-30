using FluentValidation;

namespace Nemeia.Kanban.Application.Columns.Commands.ReorderColumns
{
    public sealed class ReorderColumnsCommandValidator
    : AbstractValidator<ReorderColumnsCommand>
    {
        public ReorderColumnsCommandValidator()
        {
            RuleFor(x => x.BoardId).NotEmpty();

            RuleFor(x => x.Columns)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .Must(columns =>
                    columns.Select(x => x.ColumnId)
                        .Distinct().Count() == columns.Count)
                .WithMessage("Duplicate column identifiers.");

            RuleForEach(x => x.Columns)
                .ChildRules(column =>
                {
                    column.RuleFor(x => x.ColumnId)
                        .NotEmpty();

                    column.RuleFor(x => x.Position)
                        .GreaterThanOrEqualTo(0);
                });
        }
    }
}
