using AutoMapper;
using MediatR;
using Nemeia.Kanban.Application.Auth.DTOs;
using Nemeia.Kanban.Application.Common.Interfaces;
using Nemeia.Kanban.Application.Common.Models;
using Nemeia.Kanban.Application.Users.DTOs;
using Nemeia.Kanban.Domain.Boards.Entities;
using Nemeia.Kanban.Domain.Boards.Interfaces;
using Nemeia.Kanban.Domain.Shared.Interfaces;
using Nemeia.Kanban.Domain.Users.Entities;
using Nemeia.Kanban.Domain.Users.Interfaces;

namespace Nemeia.Kanban.Application.Auth.Commands.Register
{
    public sealed class RegisterCommandHandler(
    IUserRepository userRepository,
    IBoardRepository boardRepository,
    IPasswordHasher passwordHasher,
    IJwtTokenService jwtTokenService,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<RegisterCommand, Result<AuthResponseDto>>
    {
        public async Task<Result<AuthResponseDto>> Handle(
            RegisterCommand request,
            CancellationToken cancellationToken)
        {
            var email = request.Email
                .Trim()
                .ToLowerInvariant();

            var exists = await userRepository.ExistsByEmailAsync(
                email,
                cancellationToken);

            if (exists)
            {
                return Result.Failure<AuthResponseDto>(
                    Error.Conflict("Email already registered."));
            }

            var passwordHash =
                passwordHasher.Hash(request.Password);

            var user = new User(
                request.FullName,
                email,
                passwordHash);

            await userRepository.AddAsync(
                user,
                cancellationToken);

            var board = new Board(
                user.Id,
                "Meu projeto",
                "Meu primeiro quadro Kanban");

            await boardRepository.AddAsync(
                board,
                cancellationToken);

            await unitOfWork.SaveChangesAsync(
                cancellationToken);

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
