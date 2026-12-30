using FluentValidation;

namespace Nemeia.Kanban.Application.Cards.Commands.UpdateCard
{
    public sealed class UpdateCardCommandValidator
    : AbstractValidator<UpdateCardCommand>
    {
        public UpdateCardCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty();

            RuleFor(x => x.Title)
                .NotEmpty()
                .MaximumLength(150);

            RuleFor(x => x.Description)
                .MaximumLength(2000);

            RuleFor(x => x.Priority)
                .IsInEnum();

            RuleFor(x => x.AssignedUserId)
                .NotEqual(Guid.Empty)
                .When(x => x.AssignedUserId.HasValue);
        }
    }
}
