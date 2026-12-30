using Nemeia.Kanban.Domain.Shared.Interfaces;
using Nemeia.Kanban.Infrastructure.Context;

namespace Nemeia.Kanban.Infrastructure.Persistence
{
    public sealed class UnitOfWork : IUnitOfWork
    {
        private readonly KanbanDbContext _context;

        public UnitOfWork(KanbanDbContext context)
        {
            _context = context;
        }

        public async Task<int> SaveChangesAsync(
            CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(
                cancellationToken);
        }
    }
}
