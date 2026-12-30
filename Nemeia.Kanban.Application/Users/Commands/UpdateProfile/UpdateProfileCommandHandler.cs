using AutoMapper;
using MediatR;
using Nemeia.Kanban.Application.Common.Interfaces;
using Nemeia.Kanban.Application.Common.Models;
using Nemeia.Kanban.Application.Users.DTOs;
using Nemeia.Kanban.Domain.Shared.Interfaces;
using Nemeia.Kanban.Domain.Users.Interfaces;

namespace Nemeia.Kanban.Application.Users.Commands.UpdateProfile
{
    public sealed class UpdateProfileCommandHandler(
    IUserRepository userRepository,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<UpdateProfileCommand, Result<UserDto>>
    {
        public async Task<Result<UserDto>> Handle(
            UpdateProfileCommand request,
            CancellationToken cancellationToken)
        {
            var user = await userRepository.GetByIdAsync(
                currentUser.UserId,
                cancellationToken);

            if (user is null)
            {
                return Result.Failure<UserDto>(
                    Error.NotFound("User not found."));
            }

            user.UpdateProfile(
                request.FullName,
                request.AvatarUrl);

            await unitOfWork.SaveChangesAsync(
                cancellationToken);

            return Result.Success(mapper.Map<UserDto>(user));
        }
    }
}
