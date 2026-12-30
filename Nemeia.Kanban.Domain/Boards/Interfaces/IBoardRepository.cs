using Nemeia.Kanban.Domain.Boards.Entities;

namespace Nemeia.Kanban.Domain.Boards.Interfaces
{
    public interface IBoardRepository
    {
        Task<IReadOnlyCollection<Board>> GetAllByUserIdAsync(
            Guid userId,
            CancellationToken cancellationToken = default);

        Task<Board?> GetByIdAsync(
            Guid id,
            Guid userId,
            CancellationToken cancellationToken = default);

        Task<Board?> GetByColumnIdAsync(
            Guid columnId,
            Guid userId,
            CancellationToken cancellationToken = default);

        Task<Board?> GetByCardIdAsync(
            Guid cardId,
            Guid userId,
            CancellationToken cancellationToken = default);

        Task AddAsync(
            Board board,
            CancellationToken cancellationToken = default);

        void Update(Board board);

        void Delete(Board board);
    }
}
