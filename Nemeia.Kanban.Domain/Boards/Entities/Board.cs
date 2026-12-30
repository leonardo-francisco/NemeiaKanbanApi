using Nemeia.Kanban.Domain.Cards.Entities;
using Nemeia.Kanban.Domain.Cards.Enums;
using Nemeia.Kanban.Domain.Columns.Entities;
using Nemeia.Kanban.Domain.Shared.Entities;
using Nemeia.Kanban.Domain.Shared.Exceptions;

namespace Nemeia.Kanban.Domain.Boards.Entities
{
    public sealed class Board : AggregateRoot
    {
        private readonly List<KanbanColumn> _columns = [];

        public Guid UserId { get; private set; }

        public string Name { get; private set; } = null!;

        public string? Description { get; private set; }

        public IReadOnlyCollection<KanbanColumn> Columns =>
            _columns.AsReadOnly();

        public int TotalTasks =>
            _columns.Sum(column => column.Cards.Count);

        public int CompletedTasks =>
            _columns
                .Where(column => column.IsCompletedColumn)
                .Sum(column => column.Cards.Count);

        public int Progress =>
            TotalTasks == 0
                ? 0
                : (int)Math.Round(
                    CompletedTasks * 100.0 / TotalTasks,
                    MidpointRounding.AwayFromZero);

        private Board()
        {
        }

        public Board(
            Guid userId,
            string name,
            string? description = null)
        {
            if (userId == Guid.Empty)
                throw new DomainException("Invalid user identifier.");

            UserId = userId;

            SetName(name);
            SetDescription(description);

            CreateDefaultColumns();
        }

        public void Update(
            string name,
            string? description)
        {
            SetName(name);
            SetDescription(description);
            SetUpdatedAt();
        }

        #region Columns

        public KanbanColumn AddColumn(
            string name,
            string color,
            int position,
            bool isCompletedColumn = false)
        {
            if (position < 0 || position > _columns.Count)
                throw new DomainException("Invalid column position.");

            EnsureUniqueColumnName(name);

            var column = new KanbanColumn(
                Id,
                name,
                color,
                position,
                isCompletedColumn);

            SortColumns();

            _columns.Insert(position, column);

            NormalizeColumnPositions();

            SetUpdatedAt();

            return column;
        }

        public void UpdateColumn(
            Guid columnId,
            string name,
            string color)
        {
            var column = GetColumn(columnId);

            EnsureUniqueColumnName(name, columnId);

            column.Update(name, color);

            SetUpdatedAt();
        }

        public void SetColumnAsCompleted(
            Guid columnId,
            bool isCompleted)
        {
            var column = GetColumn(columnId);

            column.SetCompletedColumn(isCompleted);

            SetUpdatedAt();
        }

        public void RemoveColumn(Guid columnId)
        {
            var column = GetColumn(columnId);

            if (_columns.Count == 1)
                throw new DomainException(
                    "A board must contain at least one column.");

            if (column.Cards.Count > 0)
                throw new DomainException(
                    "Move or remove all cards before deleting the column.");

            _columns.Remove(column);

            NormalizeColumnPositions();

            SetUpdatedAt();
        }

        public void ReorderColumns(
            IReadOnlyDictionary<Guid, int> positions)
        {
            if (positions.Count != _columns.Count)
                throw new DomainException(
                    "All board columns must be included.");

            if (_columns.Any(column =>
                !positions.ContainsKey(column.Id)))
            {
                throw new DomainException(
                    "Invalid column identifiers.");
            }

            var expectedPositions =
                Enumerable.Range(0, _columns.Count);

            if (!positions.Values
                .OrderBy(position => position)
                .SequenceEqual(expectedPositions))
            {
                throw new DomainException(
                    "Column positions must be unique and sequential.");
            }

            foreach (var column in _columns)
            {
                column.ChangePosition(positions[column.Id]);
            }

            SortColumns();

            SetUpdatedAt();
        }

        public KanbanColumn GetColumn(Guid columnId)
        {
            return _columns.FirstOrDefault(
                column => column.Id == columnId)
                ?? throw new DomainException("Column not found.");
        }

        #endregion

        #region Cards

        public KanbanCard AddCard(
            Guid columnId,
            string title,
            string? description,
            EPriority priority,
            int position,
            DateOnly? dueDate = null,
            Guid? assignedUserId = null)
        {
            var column = GetColumn(columnId);

            var card = column.AddCard(
                title,
                description,
                priority,
                position,
                dueDate,
                assignedUserId);

            SetUpdatedAt();

            return card;
        }

        public void UpdateCard(
            Guid cardId,
            string title,
            string? description,
            EPriority priority,
            DateOnly? dueDate,
            Guid? assignedUserId)
        {
            var card = GetCard(cardId);

            card.Update(
                title,
                description,
                priority,
                dueDate,
                assignedUserId);

            SetUpdatedAt();
        }

        public void RemoveCard(Guid cardId)
        {
            var column = GetColumnByCardId(cardId);

            column.RemoveCard(cardId);

            SetUpdatedAt();
        }

        public void MoveCard(
            Guid cardId,
            Guid targetColumnId,
            int targetPosition)
        {
            var sourceColumn = GetColumnByCardId(cardId);

            var targetColumn = GetColumn(targetColumnId);

            if (sourceColumn.Id == targetColumn.Id)
            {
                sourceColumn.MoveCard(
                    cardId,
                    targetPosition);
            }
            else
            {
                if (targetPosition < 0 ||
                    targetPosition > targetColumn.Cards.Count)
                {
                    throw new DomainException(
                        "Invalid target card position.");
                }

                var card = sourceColumn.RemoveCard(cardId);

                targetColumn.InsertCard(
                    card,
                    targetPosition);
            }

            SetUpdatedAt();
        }

        public KanbanCard GetCard(Guid cardId)
        {
            return GetColumnByCardId(cardId)
                .GetCard(cardId);
        }

        private KanbanColumn GetColumnByCardId(Guid cardId)
        {
            return _columns.FirstOrDefault(column =>
                column.Cards.Any(card => card.Id == cardId))
                ?? throw new DomainException("Card not found.");
        }

        #endregion

        #region Private Methods

        private void CreateDefaultColumns()
        {
            _columns.AddRange(
            [
                new KanbanColumn(
                Id,
                "To Do",
                "#94a3b8",
                0),

            new KanbanColumn(
                Id,
                "In Progress",
                "#60a5fa",
                1),

            new KanbanColumn(
                Id,
                "Done",
                "#4ade80",
                2,
                isCompletedColumn: true)
            ]);
        }

        private void EnsureUniqueColumnName(
            string name,
            Guid? ignoredColumnId = null)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new DomainException("Column name is required.");

            var exists = _columns.Any(column =>
                column.Id != ignoredColumnId &&
                string.Equals(
                    column.Name,
                    name.Trim(),
                    StringComparison.OrdinalIgnoreCase));

            if (exists)
                throw new DomainException(
                    "A column with this name already exists.");
        }

        private void NormalizeColumnPositions()
        {
            for (var index = 0; index < _columns.Count; index++)
            {
                _columns[index].ChangePosition(index);
            }
        }

        private void SortColumns()
        {
            _columns.Sort(
                (left, right) =>
                    left.Position.CompareTo(right.Position));
        }

        private void SetName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new DomainException("Board name is required.");

            name = name.Trim();

            if (name.Length > 100)
                throw new DomainException(
                    "Board name cannot exceed 100 characters.");

            Name = name;
        }

        private void SetDescription(string? description)
        {
            if (description?.Length > 500)
                throw new DomainException(
                    "Board description cannot exceed 500 characters.");

            Description = string.IsNullOrWhiteSpace(description)
                ? null
                : description.Trim();
        }

        #endregion
    }
}
