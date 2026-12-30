using FluentValidation;

namespace Nemeia.Kanban.Application.Columns.Commands.CreateColumn
{
    public sealed class CreateColumnCommandValidator
    : AbstractValidator<CreateColumnCommand>
    {
        public CreateColumnCommandValidator()
        {
            RuleFor(x => x.BoardId).NotEmpty();

            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(50);

            RuleFor(x => x.Color)
                .NotEmpty()
                .Matches("^#[0-9a-fA-F]{6}$");

            RuleFor(x => x.Position)
                .GreaterThanOrEqualTo(0);
        }
    }
}
