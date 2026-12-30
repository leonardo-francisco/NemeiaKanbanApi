using Microsoft.EntityFrameworkCore;
using Nemeia.Kanban.Domain.Boards.Entities;
using Nemeia.Kanban.Domain.Cards.Entities;
using Nemeia.Kanban.Domain.Columns.Entities;
using Nemeia.Kanban.Domain.Users.Entities;

namespace Nemeia.Kanban.Infrastructure.Context
{
    public sealed class KanbanDbContext : DbContext
    {
        public KanbanDbContext(
            DbContextOptions<KanbanDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users => Set<User>();

        public DbSet<Board> Boards => Set<Board>();

        public DbSet<KanbanColumn> Columns => Set<KanbanColumn>();

        public DbSet<KanbanCard> Cards => Set<KanbanCard>();

        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.HasDefaultSchema("kanban");

            modelBuilder.ApplyConfigurationsFromAssembly(
                typeof(KanbanDbContext).Assembly);
        }
    }
}
