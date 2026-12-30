using FluentValidation;

namespace Nemeia.Kanban.Application.Cards.Commands.DeleteCard
{
    public sealed class DeleteCardCommandValidator
    : AbstractValidator<DeleteCardCommand>
    {
        public DeleteCardCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
        }
    }
}
