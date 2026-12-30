using Nemeia.Kanban.Domain.Shared.Entities;
using Nemeia.Kanban.Domain.Shared.Exceptions;
using System.Net.Mail;

namespace Nemeia.Kanban.Domain.Users.Entities
{
    public sealed class User : AggregateRoot
    {
        public string FullName { get; private set; } = null!;

        public string Email { get; private set; } = null!;

        public string PasswordHash { get; private set; } = null!;

        public string? AvatarUrl { get; private set; }

        public bool IsActive { get; private set; }

        private User()
        {
        }

        public User(
            string fullName,
            string email,
            string passwordHash)
        {
            SetFullName(fullName);
            SetEmail(email);
            SetPasswordHash(passwordHash);

            IsActive = true;
        }

        public void UpdateProfile(
            string fullName,
            string? avatarUrl)
        {
            SetFullName(fullName);

            AvatarUrl = string.IsNullOrWhiteSpace(avatarUrl)
                ? null
                : avatarUrl.Trim();

            SetUpdatedAt();
        }

        public void ChangeEmail(string email)
        {
            SetEmail(email);
            SetUpdatedAt();
        }

        public void ChangePassword(string passwordHash)
        {
            SetPasswordHash(passwordHash);
            SetUpdatedAt();
        }

        public void Activate()
        {
            IsActive = true;
            SetUpdatedAt();
        }

        public void Deactivate()
        {
            IsActive = false;
            SetUpdatedAt();
        }

        private void SetFullName(string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                throw new DomainException("Full name is required.");

            fullName = fullName.Trim();

            if (fullName.Length < 3 || fullName.Length > 100)
                throw new DomainException(
                    "Full name must contain between 3 and 100 characters.");

            FullName = fullName;
        }

        private void SetEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new DomainException("Email is required.");

            email = email.Trim().ToLowerInvariant();

            if (email.Length > 254 ||
                !MailAddress.TryCreate(email, out var address) ||
                address.Address != email)
            {
                throw new DomainException("Invalid email address.");
            }

            Email = email;
        }

        private void SetPasswordHash(string passwordHash)
        {
            if (string.IsNullOrWhiteSpace(passwordHash))
                throw new DomainException("Password hash is required.");

            PasswordHash = passwordHash;
        }
    }
}
