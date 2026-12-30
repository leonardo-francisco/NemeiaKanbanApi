using Nemeia.Kanban.Application.Users.DTOs;

namespace Nemeia.Kanban.Application.Auth.DTOs
{
    public sealed class AuthResponseDto
    {
        public string AccessToken { get; set; } = string.Empty;

        public DateTime ExpiresAt { get; set; }

        public UserDto User { get; set; } = null!;
    }
}
