using AutoMapper;
using MediatR;
using Nemeia.Kanban.Application.Common.Interfaces;
using Nemeia.Kanban.Application.Common.Models;
using Nemeia.Kanban.Application.Users.DTOs;
using Nemeia.Kanban.Domain.Users.Interfaces;

namespace Nemeia.Kanban.Application.Users.Queries.GetCurrentUser
{
    public sealed class GetCurrentUserQueryHandler(
    IUserRepository userRepository,
    ICurrentUserService currentUser,
    IMapper mapper)
    : IRequestHandler<GetCurrentUserQuery, Result<UserDto>>
    {
        public async Task<Result<UserDto>> Handle(
            GetCurrentUserQuery request,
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

            return Result.Success(mapper.Map<UserDto>(user));
        }
    }
}
