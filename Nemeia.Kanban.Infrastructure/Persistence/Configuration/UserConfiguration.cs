using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Nemeia.Kanban.Domain.Users.Entities;

namespace Nemeia.Kanban.Infrastructure.Persistence.Configuration
{
    public sealed class UserConfiguration
    : EntityConfiguration<User>
    {
        public override void Configure(
            EntityTypeBuilder<User> builder)
        {
            base.Configure(builder);

            builder.ToTable("Users");

            builder.Property(user => user.FullName)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(user => user.Email)
                .HasMaxLength(254)
                .IsRequired();

            builder.Property(user => user.PasswordHash)
                .HasMaxLength(512)
                .IsRequired();

            builder.Property(user => user.AvatarUrl)
                .HasMaxLength(2048)
                .IsRequired(false);

            builder.Property(user => user.IsActive)
                .IsRequired();

            builder.HasIndex(user => user.Email)
                .IsUnique()
                .HasDatabaseName("UX_Users_Email");
        }
    }
}
