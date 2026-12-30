using Microsoft.EntityFrameworkCore;
using Nemeia.Kanban.Domain.Users.Entities;
using Nemeia.Kanban.Domain.Users.Interfaces;
using Nemeia.Kanban.Infrastructure.Context;

namespace Nemeia.Kanban.Infrastructure.Repositories
{
    public sealed class UserRepository : IUserRepository
    {
        private readonly KanbanDbContext _context;

        public UserRepository(KanbanDbContext context)
        {
            _context = context;
        }

        public async Task<User?> GetByIdAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            return await _context.Users
                .FirstOrDefaultAsync(
                    user => user.Id == id,
                    cancellationToken);
        }

        public async Task<User?> GetByEmailAsync(
            string email,
            CancellationToken cancellationToken = default)
        {
            var normalizedEmail =
                email.Trim().ToLowerInvariant();

            return await _context.Users
                .FirstOrDefaultAsync(
                    user => user.Email == normalizedEmail,
                    cancellationToken);
        }

        public async Task<bool> ExistsByEmailAsync(
            string email,
            CancellationToken cancellationToken = default)
        {
            var normalizedEmail =
                email.Trim().ToLowerInvariant();

            return await _context.Users
                .AnyAsync(
                    user => user.Email == normalizedEmail,
                    cancellationToken);
        }

        public async Task AddAsync(
            User user,
            CancellationToken cancellationToken = default)
        {
            await _context.Users.AddAsync(
                user,
                cancellationToken);
        }

        public void Update(User user)
        {
            if (_context.Entry(user).State == EntityState.Detached)
            {
                _context.Users.Update(user);
            }
        }

        public void Delete(User user)
        {
            _context.Users.Remove(user);
        }
    }
}
