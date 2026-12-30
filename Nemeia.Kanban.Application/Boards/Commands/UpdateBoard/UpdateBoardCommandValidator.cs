using FluentValidation;

namespace Nemeia.Kanban.Application.Boards.Commands.UpdateBoard
{
    public sealed class UpdateBoardCommandValidator
    : AbstractValidator<UpdateBoardCommand>
    {
        public UpdateBoardCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty();

            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(x => x.Description)
                .MaximumLength(500);
        }
    }
}
