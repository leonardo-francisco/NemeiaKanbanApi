using FluentValidation;

namespace Nemeia.Kanban.Application.Users.Commands.ChangePassword
{
    public sealed class ChangePasswordCommandValidator
    : AbstractValidator<ChangePasswordCommand>
    {
        public ChangePasswordCommandValidator()
        {
            RuleFor(x => x.CurrentPassword)
                .NotEmpty()
                .MaximumLength(128);

            RuleFor(x => x.NewPassword)
                .NotEmpty()
                .Length(8, 128)
                .Matches("[A-Z]")
                .Matches("[a-z]")
                .Matches("[0-9]")
                .NotEqual(x => x.CurrentPassword);

            RuleFor(x => x.ConfirmPassword)
                .NotEmpty()
                .Equal(x => x.NewPassword);
        }
    }
}
