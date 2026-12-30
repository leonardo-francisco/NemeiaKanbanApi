using Nemeia.Kanban.Domain.Cards.Entities;
using Nemeia.Kanban.Domain.Cards.Enums;
using Nemeia.Kanban.Domain.Shared.Entities;
using Nemeia.Kanban.Domain.Shared.Exceptions;
using System.Text.RegularExpressions;

namespace Nemeia.Kanban.Domain.Columns.Entities
{
    public sealed class KanbanColumn : Entity
    {
        private readonly List<KanbanCard> _cards = [];

        public Guid BoardId { get; private set; }

        public string Name { get; private set; } = null!;

        public string Color { get; private set; } = null!;

        public int Position { get; private set; }

        public bool IsCompletedColumn { get; private set; }

        public IReadOnlyCollection<KanbanCard> Cards =>
            _cards.AsReadOnly();

        private KanbanColumn()
        {
        }

        internal KanbanColumn(
            Guid boardId,
            string name,
            string color,
            int position,
            bool isCompletedColumn = false)
        {
            if (boardId == Guid.Empty)
                throw new DomainException("Invalid board identifier.");

            BoardId = boardId;

            SetName(name);
            SetColor(color);
            SetPosition(position);

            IsCompletedColumn = isCompletedColumn;
        }

        internal void Update(
            string name,
            string color)
        {
            SetName(name);
            SetColor(color);
            SetUpdatedAt();
        }

        internal void SetCompletedColumn(bool value)
        {
            IsCompletedColumn = value;
            SetUpdatedAt();
        }

        internal KanbanCard AddCard(
            string title,
            string? description,
            EPriority priority,
            int position,
            DateOnly? dueDate = null,
            Guid? assignedUserId = null)
        {
            ValidateInsertionPosition(position);

            var card = new KanbanCard(
                Id,
                title,
                description,
                priority,
                position,
                dueDate,
                assignedUserId);

            SortCards();

            _cards.Insert(position, card);

            NormalizePositions();

            SetUpdatedAt();

            return card;
        }

        internal KanbanCard GetCard(Guid cardId)
        {
            return _cards.FirstOrDefault(card => card.Id == cardId)
                ?? throw new DomainException("Card not found.");
        }

        internal KanbanCard RemoveCard(Guid cardId)
        {
            var card = GetCard(cardId);

            _cards.Remove(card);

            NormalizePositions();

            SetUpdatedAt();

            return card;
        }

        internal void InsertCard(
            KanbanCard card,
            int position)
        {
            ValidateInsertionPosition(position);

            if (_cards.Any(item => item.Id == card.Id))
                throw new DomainException(
                    "Card already exists in this column.");

            SortCards();

            card.MoveTo(Id, position);

            _cards.Insert(position, card);

            NormalizePositions();

            SetUpdatedAt();
        }

        internal void MoveCard(
            Guid cardId,
            int position)
        {
            var card = GetCard(cardId);

            if (position < 0 || position >= _cards.Count)
                throw new DomainException("Invalid card position.");

            if (card.Position == position)
                return;

            SortCards();

            _cards.Remove(card);
            _cards.Insert(position, card);

            NormalizePositions();

            SetUpdatedAt();
        }

        internal void ChangePosition(int position)
        {
            if (Position == position)
                return;

            SetPosition(position);
            SetUpdatedAt();
        }

        private void ValidateInsertionPosition(int position)
        {
            if (position < 0 || position > _cards.Count)
                throw new DomainException("Invalid card position.");
        }

        private void NormalizePositions()
        {
            for (var index = 0; index < _cards.Count; index++)
            {
                _cards[index].ChangePosition(index);
            }
        }

        private void SortCards()
        {
            _cards.Sort(
                (left, right) => left.Position.CompareTo(right.Position));
        }

        private void SetName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new DomainException("Column name is required.");

            name = name.Trim();

            if (name.Length > 50)
                throw new DomainException(
                    "Column name cannot exceed 50 characters.");

            Name = name;
        }

        private void SetColor(string color)
        {
            if (string.IsNullOrWhiteSpace(color) ||
                !Regex.IsMatch(color, @"^#[0-9a-fA-F]{6}$"))
            {
                throw new DomainException(
                    "Column color must be a valid hexadecimal color.");
            }

            Color = color.ToLowerInvariant();
        }

        private void SetPosition(int position)
        {
            if (position < 0)
                throw new DomainException(
                    "Column position cannot be negative.");

            Position = position;
        }
    }
}
