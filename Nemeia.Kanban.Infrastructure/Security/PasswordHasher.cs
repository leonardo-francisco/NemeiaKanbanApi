using Microsoft.AspNetCore.Identity;
using Nemeia.Kanban.Application.Common.Interfaces;

namespace Nemeia.Kanban.Infrastructure.Security
{
    public sealed class PasswordHasher : IPasswordHasher
    {
        private static readonly object UserContext = new();

        private readonly Microsoft.AspNetCore.Identity.PasswordHasher<object>
            _hasher;

        public PasswordHasher()
        {
            _hasher =
                new Microsoft.AspNetCore.Identity.PasswordHasher<object>();
        }

        public string Hash(string password)
        {
            return _hasher.HashPassword(
                UserContext,
                password);
        }

        public bool Verify(
            string password,
            string passwordHash)
        {
            if (string.IsNullOrWhiteSpace(passwordHash))
                return false;

            try
            {
                var result = _hasher.VerifyHashedPassword(
                    UserContext,
                    passwordHash,
                    password);

                return result != PasswordVerificationResult.Failed;
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}
