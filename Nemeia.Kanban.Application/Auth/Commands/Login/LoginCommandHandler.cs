using AutoMapper;
using MediatR;
using Nemeia.Kanban.Application.Auth.DTOs;
using Nemeia.Kanban.Application.Common.Interfaces;
using Nemeia.Kanban.Application.Common.Models;
using Nemeia.Kanban.Application.Users.DTOs;
using Nemeia.Kanban.Domain.Users.Interfaces;

namespace Nemeia.Kanban.Application.Auth.Commands.Login
{
    public sealed class LoginCommandHandler(
    IUserRepository userRepository,
    IPasswordHasher passwordHasher,
    IJwtTokenService jwtTokenService,
    IMapper mapper)
    : IRequestHandler<LoginCommand, Result<AuthResponseDto>>
    {
        public async Task<Result<AuthResponseDto>> Handle(
            LoginCommand request,
            CancellationToken cancellationToken)
        {
            var user = await userRepository.GetByEmailAsync(
                request.Email,
                cancellationToken);

            if (user is null ||
                !passwordHasher.Verify(
                    request.Password,
                    user.PasswordHash) ||
                !user.IsActive)
            {
                return Result.Failure<AuthResponseDto>(
                    Error.Unauthorized("Invalid credentials."));
            }

            var token = jwtTokenService.GenerateToken(user);

            return Result.Success(new AuthResponseDto
            {
                AccessToken = token.AccessToken,
                ExpiresAt = token.ExpiresAt,
                User = mapper.Map<UserDto>(user)
            });
        }
    }
}
