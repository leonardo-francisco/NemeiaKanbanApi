using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Nemeia.Kanban.Domain.Shared.Entities;

namespace Nemeia.Kanban.Infrastructure.Persistence.Configuration
{
    public abstract class EntityConfiguration<TEntity>
    : IEntityTypeConfiguration<TEntity>
    where TEntity : Entity
    {
        public virtual void Configure(
            EntityTypeBuilder<TEntity> builder)
        {
            builder.HasKey(entity => entity.Id);

            builder.Property(entity => entity.Id)
                .ValueGeneratedNever()
                .IsRequired();

            builder.Property(entity => entity.CreatedAt)
                .HasColumnType("datetime2")
                .IsRequired();

            builder.Property(entity => entity.UpdatedAt)
                .HasColumnType("datetime2")
                .IsRequired(false);
        }
    }
}
