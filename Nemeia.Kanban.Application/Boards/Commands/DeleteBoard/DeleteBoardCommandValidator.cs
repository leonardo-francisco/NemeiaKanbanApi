using FluentValidation;

namespace Nemeia.Kanban.Application.Boards.Commands.DeleteBoard
{
    public sealed class DeleteBoardCommandValidator
     : AbstractValidator<DeleteBoardCommand>
    {
        public DeleteBoardCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
        }
    }
}
