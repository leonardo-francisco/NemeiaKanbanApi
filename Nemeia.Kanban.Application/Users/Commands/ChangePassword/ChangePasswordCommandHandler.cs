using MediatR;
using Nemeia.Kanban.Application.Common.Interfaces;
using Nemeia.Kanban.Application.Common.Models;
using Nemeia.Kanban.Domain.Shared.Interfaces;
using Nemeia.Kanban.Domain.Users.Interfaces;

namespace Nemeia.Kanban.Application.Users.Commands.ChangePassword
{
    public sealed class ChangePasswordCommandHandler(
    IUserRepository userRepository,
    ICurrentUserService currentUser,
    IPasswordHasher passwordHasher,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ChangePasswordCommand, Result>
    {
        public async Task<Result> Handle(
            ChangePasswordCommand request,
            CancellationToken cancellationToken)
        {
            var user = await userRepository.GetByIdAsync(
                currentUser.UserId,
                cancellationToken);

            if (user is null)
            {
                return Result.Failure(
                    Error.NotFound("User not found."));
            }

            if (!passwordHasher.Verify(
                request.CurrentPassword,
                user.PasswordHash))
            {
                return Result.Failure(
                    Error.Validation("Invalid current password."));
            }

            var passwordHash =
                passwordHasher.Hash(request.NewPassword);

            user.ChangePassword(passwordHash);

            await unitOfWork.SaveChangesAsync(
                cancellationToken);

            return Result.Success();
        }
    }
}
