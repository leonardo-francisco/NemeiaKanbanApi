using FluentValidation;

namespace Nemeia.Kanban.Application.Users.Commands.UpdateProfile
{
    public sealed class UpdateProfileCommandValidator
    : AbstractValidator<UpdateProfileCommand>
    {
        public UpdateProfileCommandValidator()
        {
            RuleFor(x => x.FullName)
                .NotEmpty()
                .Length(3, 100);

            RuleFor(x => x.AvatarUrl)
                .MaximumLength(2048);
        }
    }
}
