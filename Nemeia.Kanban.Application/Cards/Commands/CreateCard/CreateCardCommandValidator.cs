using FluentValidation;

namespace Nemeia.Kanban.Application.Cards.Commands.CreateCard
{
    public sealed class CreateCardCommandValidator
    : AbstractValidator<CreateCardCommand>
    {
        public CreateCardCommandValidator()
        {
            RuleFor(x => x.ColumnId).NotEmpty();

            RuleFor(x => x.Title)
                .NotEmpty()
                .MaximumLength(150);

            RuleFor(x => x.Description)
                .MaximumLength(2000);

            RuleFor(x => x.Priority)
                .IsInEnum();

            RuleFor(x => x.Position)
                .GreaterThanOrEqualTo(0);

            RuleFor(x => x.AssignedUserId)
                .NotEqual(Guid.Empty)
                .When(x => x.AssignedUserId.HasValue);
        }
    }
}
