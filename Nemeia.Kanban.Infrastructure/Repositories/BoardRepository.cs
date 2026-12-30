using Microsoft.EntityFrameworkCore;
using Nemeia.Kanban.Domain.Boards.Entities;
using Nemeia.Kanban.Domain.Boards.Interfaces;
using Nemeia.Kanban.Infrastructure.Context;

namespace Nemeia.Kanban.Infrastructure.Repositories
{
    public sealed class BoardRepository : IBoardRepository
    {
        private readonly KanbanDbContext _context;

        public BoardRepository(KanbanDbContext context)
        {
            _context = context;
        }

        public async Task<IReadOnlyCollection<Board>>
            GetAllByUserIdAsync(
                Guid userId,
                CancellationToken cancellationToken = default)
        {
            return await GetAggregateQuery()
                .AsNoTracking()
                .Where(board => board.UserId == userId)
                .OrderByDescending(board => board.CreatedAt)
                .ToListAsync(cancellationToken);
        }

        public async Task<Board?> GetByIdAsync(
            Guid id,
            Guid userId,
            CancellationToken cancellationToken = default)
        {
            return await GetAggregateQuery()
                .FirstOrDefaultAsync(
                    board => board.Id == id
                        && board.UserId == userId,
                    cancellationToken);
        }

        public async Task<Board?> GetByColumnIdAsync(
            Guid columnId,
            Guid userId,
            CancellationToken cancellationToken = default)
        {
            return await GetAggregateQuery()
                .FirstOrDefaultAsync(
                    board => board.UserId == userId
                        && board.Columns.Any(
                            column => column.Id == columnId),
                    cancellationToken);
        }

        public async Task<Board?> GetByCardIdAsync(
            Guid cardId,
            Guid userId,
            CancellationToken cancellationToken = default)
        {
            return await GetAggregateQuery()
                .FirstOrDefaultAsync(
                    board => board.UserId == userId
                        && board.Columns.Any(column =>
                            column.Cards.Any(
                                card => card.Id == cardId)),
                    cancellationToken);
        }

        public async Task AddAsync(
            Board board,
            CancellationToken cancellationToken = default)
        {
            await _context.Boards.AddAsync(
                board,
                cancellationToken);
        }

        public void Update(Board board)
        {
            if (_context.Entry(board).State == EntityState.Detached)
            {
                throw new InvalidOperationException(
                    "The board must be loaded and tracked before updating.");
            }
        }

        public void Delete(Board board)
        {
            _context.Boards.Remove(board);
        }

        private IQueryable<Board> GetAggregateQuery()
        {
            return _context.Boards
                .Include(board => board.Columns
                    .OrderBy(column => column.Position))
                .ThenInclude(column => column.Cards
                    .OrderBy(card => card.Position))
                .AsSingleQuery();
        }
    }
}
