using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyExpenses.Domain.Entities;

namespace MyExpenses.Infrastructure.Persistence.Configurations;

public class MovementConfiguration : IEntityTypeConfiguration<Movement>
{
    public void Configure(EntityTypeBuilder<Movement> builder)
    {
        builder.ToTable("Movements");
        builder.HasKey(m => m.Id);

        builder.Property(m => m.Amount).HasPrecision(18, 2);
        builder.Property(m => m.Description).HasMaxLength(200);
        builder.Property(m => m.Notes).HasMaxLength(500);

        builder.HasOne<Category>().WithMany()
            .HasForeignKey(m => m.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<User>().WithMany()
            .HasForeignKey(m => m.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(m => new { m.UserId, m.Date })
            .IncludeProperties(m => new { m.MovementType, m.Amount, m.CategoryId });
    }
}