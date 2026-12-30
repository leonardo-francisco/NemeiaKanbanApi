using Nemeia.Kanban.Application.Common.Interfaces;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Nemeia.Kanban.API.Services
{
    public sealed class CurrentUserService(
    IHttpContextAccessor httpContextAccessor)
    : ICurrentUserService
    {
        private ClaimsPrincipal? User =>
            httpContextAccessor.HttpContext?.User;

        public Guid UserId
        {
            get
            {
                var userId = User?.FindFirstValue(
                    JwtRegisteredClaimNames.Sub);

                if (!Guid.TryParse(userId, out var id) ||
                    id == Guid.Empty)
                {
                    throw new UnauthorizedAccessException(
                        "Invalid authenticated user.");
                }

                return id;
            }
        }

        public string? Email =>
            User?.FindFirstValue(
                JwtRegisteredClaimNames.Email);

        public bool IsAuthenticated =>
            User?.Identity?.IsAuthenticated == true;
    }
}
