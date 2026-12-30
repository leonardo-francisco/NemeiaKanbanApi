using Nemeia.Kanban.Application.Common.Models;
using Nemeia.Kanban.Domain.Users.Entities;

namespace Nemeia.Kanban.Application.Common.Interfaces
{
    public interface IJwtTokenService
    {
        TokenResult GenerateToken(User user);
    }
}
