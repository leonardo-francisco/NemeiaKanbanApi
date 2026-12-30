using FluentValidation;

namespace Nemeia.Kanban.Application.Columns.Commands.UpdateColumn
{
    public sealed class UpdateColumnCommandValidator
    : AbstractValidator<UpdateColumnCommand>
    {
        public UpdateColumnCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty();

            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(50);

            RuleFor(x => x.Color)
                .NotEmpty()
                .Matches("^#[0-9a-fA-F]{6}$");
        }
    }
}
