using FluentValidation;

namespace Nemeia.Kanban.Application.Cards.Commands.MoveCard
{
    public sealed class MoveCardCommandValidator
    : AbstractValidator<MoveCardCommand>
    {
        public MoveCardCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty();

            RuleFor(x => x.TargetColumnId).NotEmpty();

            RuleFor(x => x.TargetPosition)
                .GreaterThanOrEqualTo(0);
        }
    }
}
