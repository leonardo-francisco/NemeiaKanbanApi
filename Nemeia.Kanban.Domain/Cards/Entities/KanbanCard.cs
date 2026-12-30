using Nemeia.Kanban.Domain.Cards.Enums;
using Nemeia.Kanban.Domain.Shared.Entities;
using Nemeia.Kanban.Domain.Shared.Exceptions;

namespace Nemeia.Kanban.Domain.Cards.Entities
{
    public sealed class KanbanCard : Entity
    {
        public Guid ColumnId { get; private set; }

        public string Title { get; private set; } = null!;

        public string? Description { get; private set; }

        public EPriority Priority { get; private set; }

        public int Position { get; private set; }

        public DateOnly? DueDate { get; private set; }

        public Guid? AssignedUserId { get; private set; }

        private KanbanCard()
        {
        }

        internal KanbanCard(
            Guid columnId,
            string title,
            string? description,
            EPriority priority,
            int position,
            DateOnly? dueDate = null,
            Guid? assignedUserId = null)
        {
            SetColumn(columnId);
            SetTitle(title);
            SetDescription(description);
            SetPriority(priority);
            SetPosition(position);
            SetAssignedUser(assignedUserId);

            DueDate = dueDate;
        }

        internal void Update(
            string title,
            string? description,
            EPriority priority,
            DateOnly? dueDate,
            Guid? assignedUserId)
        {
            SetTitle(title);
            SetDescription(description);
            SetPriority(priority);
            SetAssignedUser(assignedUserId);

            DueDate = dueDate;

            SetUpdatedAt();
        }

        internal void MoveTo(
            Guid columnId,
            int position)
        {
            SetColumn(columnId);
            SetPosition(position);
            SetUpdatedAt();
        }

        internal void ChangePosition(int position)
        {
            if (Position == position)
                return;

            SetPosition(position);
            SetUpdatedAt();
        }

        private void SetTitle(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new DomainException("Card title is required.");

            title = title.Trim();

            if (title.Length > 150)
                throw new DomainException(
                    "Card title cannot exceed 150 characters.");

            Title = title;
        }

        private void SetDescription(string? description)
        {
            if (description?.Length > 2000)
                throw new DomainException(
                    "Card description cannot exceed 2000 characters.");

            Description = string.IsNullOrWhiteSpace(description)
                ? null
                : description.Trim();
        }

        private void SetPriority(EPriority priority)
        {
            if (!Enum.IsDefined(priority))
                throw new DomainException("Invalid card priority.");

            Priority = priority;
        }

        private void SetPosition(int position)
        {
            if (position < 0)
                throw new DomainException(
                    "Card position cannot be negative.");

            Position = position;
        }

        private void SetColumn(Guid columnId)
        {
            if (columnId == Guid.Empty)
                throw new DomainException("Invalid column identifier.");

            ColumnId = columnId;
        }

        private void SetAssignedUser(Guid? userId)
        {
            if (userId == Guid.Empty)
                throw new DomainException("Invalid user identifier.");

            AssignedUserId = userId;
        }
    }
}
